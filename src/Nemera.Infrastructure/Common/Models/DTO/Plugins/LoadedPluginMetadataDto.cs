#region ========================================================================= USING =====================================================================================
using System;
using System.Diagnostics;
#endregion

namespace Nemera.Infrastructure.Common.Models.DTO.Plugins;

/// <summary>
/// Data transfer object for the trust metadata of a loaded plugin.
/// </summary>
/// <remarks>
/// The Official flag is computed at load time from the plugin binary's SHA-256 hash against the embedded trust list. It is not persisted, because a plugin binary can be replaced and because each release ships a different trust list.
/// </remarks>
/// <param name="PluginId">The unique identifier of the plugin.</param>
/// <param name="AssemblyFileName">The file name of the plugin assembly.</param>
/// <param name="IsOfficial">Whether the plugin assembly matches a trusted bundled plugin binary.</param>
[DebuggerDisplay("AssemblyFileName: {AssemblyFileName}, IsOfficial: {IsOfficial}")]
internal sealed record LoadedPluginMetadataDto(
    Guid PluginId,
    string AssemblyFileName,
    bool IsOfficial
);
