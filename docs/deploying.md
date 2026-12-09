# Deploying OttawaVsGatineau

The deployment of this API and of its site on Railway is written in French in [`operations/deploiement.md`](operations/deploiement.md): the image (`Dockerfile`, `.dockerignore`), what Railway gives the container (`.railway/railway.ts`), the address of the visitor behind the edge of Railway (`ForwardedHeaders__RailwayEdge`, never `KnownProxies`, since Railway publishes no address for its edge), the health check `GET /health` and the migrations of production, applied before the API that needs them is deployed. HardSlice generated this file with `0.3.0-preview.4` and `0.3.0-preview.5` (task 5.H of the roadmap): it keeps here only what HardSlice writes on the logs and on the outbox, which the guide in French points to.

## The logs

The container writes its logs to the console, for the host to collect. The levels of the section `Logging` of `src/OttawaVsGatineau/appsettings.json` hold in every environment: `Information` for the application, such as the line that the pipeline writes for each command and query, and `Warning` for `Microsoft.AspNetCore`, which would write several lines per request, and for `Microsoft.EntityFrameworkCore.Database.Command`, which would write the SQL of every command sent to the database, those of a recurring command at each cycle included. A failed SQL command is still logged, as an error. To read the SQL for a while, the host sets `Logging__LogLevel__Microsoft.EntityFrameworkCore.Database.Command` to `Information`, then removes it. The values of the parameters stay hidden, written `?`.

## The outbox

An external effect of a command, such as an e-mail or a call to another system, is produced by an after-commit handler, an `IAfterCommitHandler<TEvent>` that its module registers with `AddAfterCommitHandler<TEvent, THandler>("<stable name>")`. The command writes one message per such handler of each event it raises to the table `outbox_messages`, in its own transaction: a command rolled back writes none. Once it has committed, `OutboxPublisher`, a hosted service of `src/OttawaVsGatineau/Shared/Messaging/`, publishes the message to its handler, at least once, with its id as the idempotency key of the effect, and marks it published with what the handler changed. Each instance of the API publishes: two instances never publish a message at the same time, and an instance that stops leaves its messages to another one once their lease ends. An instance that stops after the effect and before the mark publishes it again, so the handler gives its key to the external service when the service accepts one. No order is kept between messages.

| Setting | Default | What it sets |
|---|---|---|
| `Outbox__PollInterval` | `00:00:05` | How often each instance looks for messages, besides the commit of a command of its own that wrote one. |
| `Outbox__Lease` | `00:05:00` | How long an instance holds the messages it reserved. The handler is cancelled at its end, and another instance may publish them. |
| `Outbox__RetryDelay` | `00:00:10` | The delay before the second attempt of a failed message, doubled at each attempt after it. |
| `Outbox__MaxRetryDelay` | `01:00:00` | The longest delay between two attempts. |
| `Outbox__MaxAttempts` | `10` | The attempts of a message before it fails for good. |
| `Outbox__Retention` | `7.00:00:00` | How long a published message is kept before the purge deletes it, at most once an hour. |
| `Outbox__MaxPendingAge` | `00:15:00` | The age of the oldest pending message past which `GET /health/outbox` answers 503. |

An invalid setting stops the start of the application. Every instant of the outbox comes from the clock of the application, never from the database.

A failed attempt is logged as a `Warning` and attempted again after its delay. After the last attempt, the message fails for good: it is logged as an `Error`, with the exception, the stable names of its event and its handler, its id and its attempts, never its payload, so that an error collector set on `Error`, such as Sentry through `ILogger`, receives it. The handler then records the failure, such as an e-mail marked as failed. A message whose event or handler is no longer registered, or whose payload no longer reads, fails for good at its first attempt.

`GET /health/outbox` answers 200 while every message is published in time, and 503 with its description while a message has failed for good, while the oldest pending message was written longer than `Outbox:MaxPendingAge` ago, or while the database is out of reach. Give it to a monitor that alerts, never to the host as the health check of a deployment: `GET /health` stays the one that the host calls. Its description counts the messages and never shows their content.

The payload of a message, the event in JSON, is cleared when the message is published, so a secret that the event carries for its effect, such as the token of a link sent by e-mail, stays in the database only until then. A message that failed for good keeps its payload. Once the cause is fixed, such as a key of the provider renewed, put it back in the queue with its id, from the log line or this query:

```sql
SELECT id, event_name, handler_name, attempts, failed_at, last_error FROM outbox_messages WHERE failed_at IS NOT NULL ORDER BY id;
UPDATE outbox_messages SET failed_at = NULL, attempts = 0, next_attempt_at = written_at, last_error = NULL WHERE id = '<id of the message>';
```

A failed message is never purged until it is requeued, then published.

### Changing an event that has pending messages

Each message stores the stable name of its event, from its `[DomainEventName("<module>.<event>")]`, and the name of its handler, never the names of their .NET types. Before a deployment that changes an event or its handler, count the messages of that name that wait:

```sql
SELECT handler_name, count(*) FROM outbox_messages WHERE event_name = '<stable name>' AND published_at IS NULL GROUP BY handler_name;
```

- Renaming or moving the type of the event or of its handler changes nothing: their names stay.
- Adding a property to the event requires a default value, which a message written before does not have.
- Removing a property changes nothing: the payload of a message written before is read without it.
- Renaming a property, changing its type, or changing what the event means requires a new event under a new name. Keep the former type and its handler until the query above finds no pending message of the former name, then remove them in a later deployment. Never reuse a name for another meaning.
- Renaming the stable name of a handler, or removing a handler, while messages of it wait fails them for good, as an unknown name.

