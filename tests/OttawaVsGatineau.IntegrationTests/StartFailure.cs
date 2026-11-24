using System.Collections.Concurrent;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Logging;

namespace OttawaVsGatineau.IntegrationTests;

// Why an instance of the application did not start, such as the exception of a service built at start (AddSingletonBuiltAtStart):
// give it to the instance with builder.ConfigureLogging(logging => logging.AddProvider(failure)), then read it with Of<TException>.
// Program runs the host on its own thread and disposes it once its start failed: WebApplicationFactory throws the exception, or
// ObjectDisposedException when Program disposed the host first. The host logs the exception before either, which this provider keeps.
internal sealed class StartFailure : ILoggerProvider
{
    private readonly ConcurrentQueue<Exception> _errors = new();

    // The exception TException that stopped the start of app, which the test expects: it fails when app starts.
    public TException Of<TException>(WebApplicationFactory<Program> app) where TException : Exception
    {
        var thrown = Should.Throw<Exception>(() => app.CreateClient());
        if (thrown is not ObjectDisposedException)
            thrown.ShouldBeOfType<TException>();

        return _errors.OfType<TException>().FirstOrDefault()
            ?? throw new ShouldAssertException($"The application logged no {typeof(TException).Name} when its start failed with {thrown.GetType().Name}: {thrown.Message}");
    }

    public ILogger CreateLogger(string categoryName) => new Logger(_errors);

    public void Dispose()
    {
    }

    private sealed class Logger(ConcurrentQueue<Exception> errors) : ILogger
    {
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (logLevel >= LogLevel.Error && exception is not null)
                errors.Enqueue(exception);
        }

        public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Error;

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
    }
}
