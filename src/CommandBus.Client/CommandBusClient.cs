using CommandBus.Abstractions.Models;
using System.Net.Http.Json;
using System.Text;

namespace CommandBus.Client;

/// <summary>
/// Typed HTTP client for talking to a command bus server. Handles both JSON-based
/// and shell-style command execution, plus schema retrieval.
/// </summary>
/// <remarks>
/// Register this with <c>services.AddHttpClient&lt;CommandBusClient&gt;()</c> and configure
/// the base address to point at your command bus endpoint path.
/// </remarks>
public sealed class CommandBusClient(HttpClient httpClient)
{
    /// <summary>
    /// Sends a structured command request and returns the response body as a string.
    /// Throws if the server returns a non-success status code.
    /// </summary>
    /// <param name="request">The structured command request to execute.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The response body content as a string.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the server returns an error status code.</exception>
    public async Task<string> ExecuteCommandAsync(CommandBusRequest request, CancellationToken cancellationToken)
    {
        var content = JsonContent.Create(request);
        using var response = await httpClient.PostAsync("/", content, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            string errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new InvalidOperationException($"Command execution failed with status code {response.StatusCode}: {errorContent}");
        }

        return await response.Content.ReadAsStringAsync(cancellationToken);
    }

    /// <summary>
    /// Sends a raw shell-style command string (e.g. "remote add origin https://... --force")
    /// and returns the response body as a string.
    /// </summary>
    /// <param name="command">The command line text to execute.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The response body content as a string.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the server returns an error status code.</exception>
    public async Task<string> ExecuteCommandAsync(string command, CancellationToken cancellationToken)
    {
        var content = new StringContent(command, Encoding.UTF8, "text/plain");
        using var response = await httpClient.PostAsync("/shell", content, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            string errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new InvalidOperationException($"Command execution failed with status code {response.StatusCode}: {errorContent}");
        }

        return await response.Content.ReadAsStringAsync(cancellationToken);
    }

    /// <summary>
    /// Sends a structured command request and returns the response as a raw stream.
    /// Useful when you expect large output and want to process it incrementally.
    /// </summary>
    /// <param name="request">The structured command request to execute.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>A stream containing the response body.</returns>
    public async Task<Stream> ExecuteCommandAsStreamAsync(CommandBusRequest request, CancellationToken cancellationToken)
    {
        var content = JsonContent.Create(request);
        using var response = await httpClient.PostAsync("/", content, cancellationToken);

        return await response.Content.ReadAsStreamAsync(cancellationToken);
    }

    /// <summary>
    /// Sends a raw shell-style command and returns the response as a stream.
    /// Useful for streaming large outputs without buffering everything in memory.
    /// </summary>
    /// <param name="command">The command line text to execute.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>A stream containing the response body.</returns>
    public async Task<Stream> ExecuteCommandAsStreamAsync(string command, CancellationToken cancellationToken)
    {
        var content = new StringContent(command, Encoding.UTF8, "text/plain");
        using var response = await httpClient.PostAsync("/shell", content, cancellationToken);

        return await response.Content.ReadAsStreamAsync(cancellationToken);
    }

    /// <summary>
    /// Fetches the full command tree schema from the server. Handy for building
    /// dynamic UIs or generating documentation about available commands.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The root-level command schema describing all registered commands.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the schema couldn't be retrieved.</exception>
    public async Task<CommandSchema> GetCommandSchemaAsync(CancellationToken cancellationToken)
    {
        var response = await httpClient.GetFromJsonAsync<CommandSchema>("/schema", cancellationToken)
            ?? throw new InvalidOperationException($"Failed to retrieve command schema with status code");

        return response;
    }
}
