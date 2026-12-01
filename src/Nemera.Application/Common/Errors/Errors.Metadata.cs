#region ========================================================================= USING =====================================================================================
using Nemera.Domain.Common.Primitives;
#endregion

namespace Nemera.Application.Common.Errors;

/// <summary>
/// Application metadata related error types.
/// </summary>
public static partial class Errors
{
    /// <summary>
    /// Error types for application metadata operations.
    /// </summary>
    public static class Metadata
    {
        /// <summary>
        /// Gets the error that reports that the metadata of a media item cannot be <see langword="null"/>.
        /// </summary>
        public static Error MetadataCannotBeNull => Error.Validation(description: nameof(MetadataCannotBeNull));
    }
}
