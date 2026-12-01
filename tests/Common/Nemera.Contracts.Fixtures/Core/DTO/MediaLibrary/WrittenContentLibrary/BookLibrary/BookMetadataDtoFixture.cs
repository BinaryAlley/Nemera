#region ========================================================================= USING =====================================================================================
using Bogus;
using Nemera.Contracts.DTO.MediaContributors;
using Nemera.Contracts.DTO.MediaLibrary.WrittenContentLibrary;
using Nemera.Contracts.DTO.MediaLibrary.WrittenContentLibrary.BookLibrary;
using Nemera.Contracts.Fixtures.Core.DTO.MediaLibrary.WrittenContentLibrary;
using Nemera.Domain.SharedKernel.Common.Enums.BookLibrary;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
#endregion

namespace Nemera.Contracts.Fixtures.Core.DTO.MediaLibrary.WrittenContentLibrary.BookLibrary;

/// <summary>
/// Fixture class for the <see cref="BookMetadataDto"/> record.
/// </summary>
[ExcludeFromCodeCoverage]
public class BookMetadataDtoFixture
{
    private readonly Faker _faker = new();
    private readonly WrittenContentMetadataDtoFixture _writtenContentMetadataDtoFixture = new();

    /// <summary>
    /// Creates a random valid <see cref="BookMetadataDto"/>.
    /// </summary>
    /// <param name="metadata">Optional. The written content metadata of the book.</param>
    /// <param name="format">Optional. The format of the book.</param>
    /// <param name="edition">Optional. The edition of the book.</param>
    /// <param name="volumeNumber">Optional. The volume or book number in the series.</param>
    /// <param name="series">Optional. The series the book is part of.</param>
    /// <param name="asin">Optional. The ASIN of the book.</param>
    /// <param name="goodreadsId">Optional. The Goodreads ID of the book.</param>
    /// <param name="lccn">Optional. The LCCN of the book.</param>
    /// <param name="oclcNumber">Optional. The OCLC number of the book.</param>
    /// <param name="openLibraryId">Optional. The Open Library ID of the book.</param>
    /// <param name="libraryThingId">Optional. The LibraryThing ID of the book.</param>
    /// <param name="googleBooksId">Optional. The Google Books ID of the book.</param>
    /// <param name="barnesAndNobleId">Optional. The Barnes and Noble ID of the book.</param>
    /// <param name="appleBooksId">Optional. The Apple Books ID of the book.</param>
    /// <param name="isbns">Optional. The ISBNs of the book.</param>
    /// <param name="contributors">Optional. The contributors of the book.</param>
    /// <param name="ratings">Optional. The ratings of the book.</param>
    /// <param name="coverImagePath">Optional. The path of the cover image of the book.</param>
    /// <param name="includeMetadata">Whether the written content metadata should be included, or forced to <see langword="null"/>.</param>
    /// <param name="includeFormat">Whether the format should be included, or forced to <see langword="null"/>.</param>
    /// <param name="includeVolumeNumber">Whether the volume number should be included, or forced to <see langword="null"/>.</param>
    /// <returns>The created <see cref="BookMetadataDto"/>.</returns>
    public BookMetadataDto Create(
        WrittenContentMetadataDto? metadata = null,
        BookFormat? format = null,
        string? edition = null,
        float? volumeNumber = null,
        BookSeriesDto? series = null,
        string? asin = null,
        string? goodreadsId = null,
        string? lccn = null,
        string? oclcNumber = null,
        string? openLibraryId = null,
        string? libraryThingId = null,
        string? googleBooksId = null,
        string? barnesAndNobleId = null,
        string? appleBooksId = null,
        List<IsbnDto>? isbns = null,
        List<MediaContributorDto>? contributors = null,
        List<BookRatingDto>? ratings = null,
        string? coverImagePath = null,
        bool includeMetadata = true,
        bool includeFormat = true,
        bool includeVolumeNumber = true)
    {
        return new BookMetadataDto(
            includeMetadata ? (metadata ?? _writtenContentMetadataDtoFixture.Create()) : null,
            includeFormat ? (format ?? _faker.PickRandom<BookFormat>()) : null,
            edition,
            includeVolumeNumber ? (volumeNumber ?? _faker.Random.Int(1, 10)) : null,
            series,
            asin,
            goodreadsId,
            lccn,
            oclcNumber,
            openLibraryId,
            libraryThingId,
            googleBooksId,
            barnesAndNobleId,
            appleBooksId,
            isbns,
            contributors,
            ratings,
            coverImagePath);
    }

    /// <summary>
    /// Creates a list of <see cref="BookMetadataDto"/>.
    /// </summary>
    /// <param name="count">The number of elements to create.</param>
    /// <returns>The created list.</returns>
    public List<BookMetadataDto> CreateMany(int count = 3)
    {
        return [.. Enumerable.Range(0, count).Select(_ => Create())];
    }
}
