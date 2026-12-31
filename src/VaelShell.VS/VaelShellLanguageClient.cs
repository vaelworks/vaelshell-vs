using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.LanguageServer.Client;
using Microsoft.VisualStudio.Threading;
using Microsoft.VisualStudio.Utilities;

namespace VaelShell.VS
{
    /// <summary>
    /// Language Server client for VaelShell. Visual Studio activates it for
    /// <c>vaelshell</c> content (<c>.vsh</c> / <c>.vash</c> / <c>.vshm</c> files); activation spawns
    /// <c>vsh lsp</c> (or <c>%VSH_LSP_PATH%</c> when set) and speaks LSP to it over the
    /// process's redirected stdin/stdout, giving diagnostics, completions, hover,
    /// and document symbols.
    /// </summary>
    [ContentType("vaelshell")]
    [Export(typeof(ILanguageClient))]
    public sealed class VaelShellLanguageClient : ILanguageClient
    {
        private Process _serverProcess;

        /// <summary>Raised by Visual Studio when the server should be started.</summary>
        public event AsyncEventHandler<EventArgs> StartAsync;

        /// <summary>Raised by Visual Studio when the server should be stopped.</summary>
        public event AsyncEventHandler<EventArgs> StopAsync;

        /// <inheritdoc />
        public string Name => "VaelShell Language Server";

        /// <inheritdoc />
        public IEnumerable<string> ConfigurationSections => null;

        /// <inheritdoc />
        public object InitializationOptions => null;

        /// <inheritdoc />
        public IEnumerable<string> FilesToWatch => new[] { "**/*.vsh", "**/*.vash", "**/*.vshm" };

        /// <inheritdoc />
        public bool ShowNotificationOnInitializeFailed => true;

        /// <summary>
        /// Spawns <c>vsh lsp</c> (or <c>%VSH_LSP_PATH%</c> when set) with redirected
        /// stdin/stdout and returns a <see cref="Connection"/> over those streams
        /// (server stdout is the read stream, server stdin is the write stream).
        /// </summary>
        public Task<Connection> ActivateAsync(CancellationToken token)
        {
            token.ThrowIfCancellationRequested();

            string lspPath = Environment.GetEnvironmentVariable("VSH_LSP_PATH");
            if (string.IsNullOrWhiteSpace(lspPath))
            {
                lspPath = "vsh";
            }

            var startInfo = new ProcessStartInfo
            {
                FileName = lspPath,
                Arguments = "lsp",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
            };

            _serverProcess = Process.Start(startInfo);
            if (_serverProcess == null)
            {
                throw new InvalidOperationException("Failed to start VaelShell language server: " + lspPath + " lsp");
            }

            var connection = new Connection(
                _serverProcess.StandardOutput.BaseStream,
                _serverProcess.StandardInput.BaseStream);
            return Task.FromResult(connection);
        }

        /// <summary>Starts the server immediately by raising <see cref="StartAsync"/>.</summary>
        public async Task OnLoadedAsync()
        {
            if (StartAsync != null)
            {
                await StartAsync.InvokeAsync(this, EventArgs.Empty);
            }
        }

        /// <inheritdoc />
        public Task OnServerInitializedAsync()
        {
            return Task.CompletedTask;
        }

        /// <summary>
        /// Reports server startup failure (missing <c>vsh</c> on PATH is the usual cause)
        /// so Visual Studio can show it to the user.
        /// </summary>
        public Task<InitializationFailureContext> OnServerInitializeFailedAsync(
            ILanguageClientInitializationInfo initializationState)
        {
            string message = "VaelShell Language Server failed to initialize. " +
                "Make sure `vsh` is on PATH, or set %VSH_LSP_PATH% to the full path of vsh.";
            string exception = initializationState?.InitializationException?.ToString() ?? string.Empty;
            if (!string.IsNullOrEmpty(exception))
            {
                message = message + "\n" + exception;
            }

            var failureContext = new InitializationFailureContext
            {
                FailureMessage = message,
            };
            return Task.FromResult(failureContext);
        }
    }
}
