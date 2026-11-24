using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Shared.Messaging;
using OttawaVsGatineau.Shared.Persistence;

namespace OttawaVsGatineau.IntegrationTests.Shared.Behaviors;

// Domain events published to handlers registered for these tests only: those of Probe, an aggregate that only these tests map,
public sealed class DomainEventPublisherTests(PostgresDatabase database)
{
    // Without any module: the command handler tracks an aggregate that raised two events, which are published in order to their
    // handler, inside the transaction of the command.
    [Fact]
    public async Task Publishes_the_events_of_a_tracked_aggregate_in_order_inside_the_command_transaction()
    {
        var id = Guid.NewGuid();
        var observations = new List<ProbeObservation>();
        await using var app = App(services => services
            .ConfigureDbContext<AppDbContext>(options => options.ReplaceService<IModelCustomizer, ProbeModelCustomizer>())
            .AddSingleton(observations)
            .AddScoped<IRequestHandler<RaiseProbeEvents, bool>, RaiseProbeEventsHandler>()
            .AddScoped<IDomainEventHandler<ProbeRaised>, ObservingProbeHandler>());
        await using var scope = app.Services.CreateAsyncScope();

        await scope.ServiceProvider.GetRequiredService<IMediator>().Send(new RaiseProbeEvents(id, 2), TestContext.Current.CancellationToken);

        observations.ShouldBe([new ProbeObservation(id, 1, InTransaction: true), new ProbeObservation(id, 2, InTransaction: true)]);
    }

    public sealed record RaiseProbeEvents(Guid Id, int Count) : ICommand<bool>;

    public sealed record ProbeRaised(Guid ProbeId, int Order) : IDomainEvent;

    public sealed record ProbeObservation(Guid ProbeId, int Order, bool InTransaction);

    // An aggregate of these tests: attached unchanged, it is never saved, so it needs no table.
    public sealed class Probe : IAggregateRoot
    {
        private readonly List<IDomainEvent> _domainEvents = [];

        private Probe(Guid id) => Id = id;

        public Guid Id { get; }

        public static Probe Raise(Guid id, int count)
        {
            var probe = new Probe(id);
            for (var order = 1; order <= count; order++)
                probe._domainEvents.Add(new ProbeRaised(id, order));
            return probe;
        }

        public IReadOnlyList<IDomainEvent> DequeueDomainEvents()
        {
            var domainEvents = _domainEvents.ToArray();
            _domainEvents.Clear();
            return domainEvents;
        }
    }

    // Adds Probe to the model of AppDbContext for these tests, beside the mappings of the modules.
    private sealed class ProbeModelCustomizer(ModelCustomizerDependencies dependencies) : RelationalModelCustomizer(dependencies)
    {
        public override void Customize(ModelBuilder modelBuilder, DbContext context)
        {
            base.Customize(modelBuilder, context);
            modelBuilder.Entity<Probe>().HasKey(probe => probe.Id);
        }
    }

    private sealed class RaiseProbeEventsHandler(AppDbContext db) : IRequestHandler<RaiseProbeEvents, bool>
    {
        public Task<bool> Handle(RaiseProbeEvents command, CancellationToken cancellationToken)
        {
            db.Attach(Probe.Raise(command.Id, command.Count));
            return Task.FromResult(true);
        }
    }

    private sealed class ObservingProbeHandler(AppDbContext db, List<ProbeObservation> observations) : IDomainEventHandler<ProbeRaised>
    {
        public Task Handle(ProbeRaised domainEvent, CancellationToken cancellationToken)
        {
            observations.Add(new ProbeObservation(domainEvent.ProbeId, domainEvent.Order, db.Database.CurrentTransaction is not null));
            return Task.CompletedTask;
        }
    }

    private WebApplicationFactory<Program> App(Action<IServiceCollection> handlers) =>
        new AppFactory(database).WithWebHostBuilder(builder => builder.ConfigureTestServices(handlers));
}
