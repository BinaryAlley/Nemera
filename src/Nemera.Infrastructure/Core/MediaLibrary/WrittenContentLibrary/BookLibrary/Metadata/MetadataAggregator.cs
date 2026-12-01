#region ========================================================================= USING =====================================================================================
using Nemera.Contracts.DTO.MediaLibrary.WrittenContentLibrary;
using Nemera.Contracts.DTO.MediaLibrary.WrittenContentLibrary.BookLibrary;
using Nemera.Infrastructure.Common.Metadata;
#endregion

namespace Nemera.Infrastructure.Core.MediaLibrary.WrittenContentLibrary.BookLibrary.Metadata;

/// <summary>
/// Merges the book metadata returned by multiple metadata providers into a single book metadata, giving priority to the first provider that provides a value for each field.
/// </summary>
internal static class MetadataAggregator
{
    /// <summary>
    /// Merges <paramref name="first"/> with <paramref name="second"/>, keeping the first non-empty value of each scalar field, and the union of the collection fields.
    /// </summary>
    /// <param name="first">The first metadata to merge, whose values have priority.</param>
    /// <param name="second">The second metadata to merge, filling the fields that the first metadata lacks.</param>
    /// <returns>The merged metadata.</returns>
    public static BookMetadataDto Merge(BookMetadataDto first, BookMetadataDto second)
    {
        return new BookMetadataDto(
            MergeWrittenContentMetadata(first.Metadata, second.Metadata),
            MetadataMerge.First(first.Format, second.Format),
            MetadataMerge.First(first.Edition, second.Edition),
            MetadataMerge.First(first.VolumeNumber, second.VolumeNumber),
            MetadataMerge.First(first.Series, second.Series),
            MetadataMerge.First(first.ASIN, second.ASIN),
            MetadataMerge.First(first.GoodreadsId, second.GoodreadsId),
            MetadataMerge.First(first.LCCN, second.LCCN),
            MetadataMerge.First(first.OCLCNumber, second.OCLCNumber),
            MetadataMerge.First(first.OpenLibraryId, second.OpenLibraryId),
            MetadataMerge.First(first.LibraryThingId, second.LibraryThingId),
            MetadataMerge.First(first.GoogleBooksId, second.GoogleBooksId),
            MetadataMerge.First(first.BarnesAndNobleId, second.BarnesAndNobleId),
            MetadataMerge.First(first.AppleBooksId, second.AppleBooksId),
            MetadataMerge.Union(first.Isbns, second.Isbns, isbn => isbn.Value),
            MetadataMerge.Union(first.Contributors, second.Contributors, contributor => $"{contributor.Name?.DisplayName}|{contributor.Role}"),
            MetadataMerge.Union(first.Ratings, second.Ratings, rating => rating.Source?.ToString()),
            MetadataMerge.First(first.CoverImagePath, second.CoverImagePath));
    }

    /// <summary>
    /// Merges the written content metadata of the two metadata, keeping the first non-empty value of each field, and the union of the collection fields.
    /// </summary>
    /// <param name="first">The first written content metadata, whose values have priority.</param>
    /// <param name="second">The second written content metadata, filling the fields that the first one lacks.</param>
    /// <returns>The merged written content metadata, or <see langword="null"/> when both are <see langword="null"/>.</returns>
    private static WrittenContentMetadataDto? MergeWrittenContentMetadata(WrittenContentMetadataDto? first, WrittenContentMetadataDto? second)
    {
        if (first is null && second is null)
            return null;

        return new WrittenContentMetadataDto(
            MetadataMerge.First(first?.Title, second?.Title),
            MetadataMerge.First(first?.OriginalTitle, second?.OriginalTitle),
            MetadataMerge.First(first?.Description, second?.Description),
            MetadataMerge.MergeReleaseInfo(first?.ReleaseInfo, second?.ReleaseInfo),
            MetadataMerge.Union(first?.Genres, second?.Genres, genre => genre.Name),
            MetadataMerge.Union(first?.Tags, second?.Tags, tag => tag.Name),
            MetadataMerge.First(first?.Language, second?.Language),
            MetadataMerge.First(first?.OriginalLanguage, second?.OriginalLanguage),
            MetadataMerge.First(first?.Publisher, second?.Publisher),
            MetadataMerge.First(first?.PageCount, second?.PageCount));
    }
}
