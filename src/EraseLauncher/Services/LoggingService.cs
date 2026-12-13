using EraseLauncher.Models;

namespace EraseLauncher.Services;

public sealed class LoggingService
{
    // All launcher services append to the same daily log, even across instances.
    private static readonly SemaphoreSlim Gate = new(1, 1);

    public async Task InfoAsync(string message, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(AppPaths.Logs);
        var line = $"{DateTimeOffset.Now:O} [INFO] {message}{Environment.NewLine}";
        var path = Path.Combine(AppPaths.Logs, $"launcher-{DateTime.UtcNow:yyyy-MM-dd}.log");

        await Gate.WaitAsync(cancellationToken);
        try
        {
            await File.AppendAllTextAsync(path, line, cancellationToken);
        }
        finally
        {
            Gate.Release();
        }
    }
}
