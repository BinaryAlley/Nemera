#region ========================================================================= USING =====================================================================================
using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Security.Cryptography;
#endregion

namespace Nemera.Presentation.Api.Fixtures.Core.Plugins;

/// <summary>
/// Fixture class for computing the SHA-256 checksums of bundled plugin files.
/// </summary>
[ExcludeFromCodeCoverage]
public class BundledPluginFileHashFixture
{
    /// <summary>
    /// Computes the SHA-256 checksum of the file at <paramref name="path"/>, in the uppercase hexadecimal form the trust manifest uses.
    /// </summary>
    /// <param name="path">The path of the file to hash.</param>
    /// <returns>The uppercase hexadecimal SHA-256 checksum.</returns>
    public string Create(string path)
    {
        // Convert.ToHexString returns uppercase hexadecimal, which is the form the trust manifest uses.
        using (FileStream fileStream = new(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            return Convert.ToHexString(SHA256.HashData(fileStream));
    }
}
