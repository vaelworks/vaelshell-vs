using System.ComponentModel.Composition;
using Microsoft.VisualStudio.LanguageServer.Client;
using Microsoft.VisualStudio.Utilities;

namespace VaelShell.VS
{
    /// <summary>
    /// Declares the <c>vaelshell</c> content type and maps the <c>.vsh</c>,
    /// <c>.vash</c> and <c>.vshm</c> file extensions to it, so Visual Studio brokers (including the
    /// Language Server client and TextMate highlighting) pick VaelShell up.
    /// </summary>
    public static class VaelShellContentDefinition
    {
#pragma warning disable 0649 // Fields are populated by MEF composition, not by code.

        /// <summary>The <c>vaelshell</c> content type, derived from the code-remote definition.</summary>
        [Export]
        [Name("vaelshell")]
        [BaseDefinition(CodeRemoteContentDefinition.CodeRemoteContentTypeName)]
        internal static ContentTypeDefinition VaelShellContentTypeDefinition;

        /// <summary>Maps the <c>.vsh</c> extension to the <c>vaelshell</c> content type.</summary>
        [Export]
        [FileExtension(".vsh")]
        [ContentType("vaelshell")]
        internal static FileExtensionToContentTypeDefinition VaelShellFileExtensionDefinition;

        /// <summary>Maps the <c>.vash</c> extension to the <c>vaelshell</c> content type.</summary>
        [Export]
        [FileExtension(".vash")]
        [ContentType("vaelshell")]
        internal static FileExtensionToContentTypeDefinition VaelShellVashFileExtensionDefinition;

        /// <summary>Maps the <c>.vshm</c> extension to the <c>vaelshell</c> content type.</summary>
        [Export]
        [FileExtension(".vshm")]
        [ContentType("vaelshell")]
        internal static FileExtensionToContentTypeDefinition VaelShellModuleFileExtensionDefinition;

#pragma warning restore 0649
    }
}
