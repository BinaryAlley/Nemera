#region ========================================================================= USING =====================================================================================
using Nemera.Contracts.DTO.MediaLibrary.WrittenContentLibrary;
using Nemera.Contracts.DTO.MediaLibrary.WrittenContentLibrary.BookLibrary;
using Nemera.Contracts.Fixtures.Core.DTO.Common;
using Nemera.Contracts.Fixtures.Core.DTO.MediaContributors;
using Nemera.Contracts.Fixtures.Core.DTO.MediaLibrary.WrittenContentLibrary;
using Nemera.Contracts.Fixtures.Core.DTO.MediaLibrary.WrittenContentLibrary.BookLibrary;
using Nemera.Domain.SharedKernel.Common.Enums.BookLibrary;
using Nemera.Domain.SharedKernel.Common.Enums.Common;
using Nemera.Domain.SharedKernel.Common.Enums.MediaContributors;
using Nemera.Infrastructure.Core.MediaLibrary.WrittenContentLibrary.BookLibrary.Metadata;
using System;
using System.Diagnostics.CodeAnalysis;
#endregion

namespace Nemera.Infrastructure.UnitTests.Core.MediaLibrary.WrittenContentLibrary.BookLibrary.Metadata;

/// <summary>
/// Contains unit tests for the <see cref="MetadataAggregator"/> class.
/// </summary>
[ExcludeFromCodeCoverage]
public class MetadataAggregatorTests
{
    private readonly BookMetadataDtoFixture _bookMetadataDtoFixture = new();
    private readonly WrittenContentMetadataDtoFixture _writtenContentMetadataDtoFixture = new();
    private readonly MediaContributorDtoFixture _mediaContributorDtoFixture = new();
    private readonly IsbnDtoFixture _isbnDtoFixture = new();
    private readonly BookRatingDtoFixture _bookRatingDtoFixture = new();
    private readonly ReleaseInfoDtoFixture _releaseInfoDtoFixture = new();
    private readonly GenreDtoFixture _genreDtoFixture = new();
    private readonly TagDtoFixture _tagDtoFixture = new();
    private readonly LanguageInfoDtoFixture _languageInfoDtoFixture = new();

    [Fact]
    public void Merge_WhenBothMetadataHaveScalarValues_ShouldKeepTheFirstValues()
    {
        // Arrange
        BookMetadataDto first = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "First Title",
                originalTitle: "First Original Title",
                description: "First Description",
                publisher: "First Publisher",
                pageCount: 100,
                includeReleaseInfo: false,
                includeGenres: false,
                includeTags: false,
                includeLanguage: false),
            format: BookFormat.Hardcover,
            edition: "First Edition",
            volumeNumber: 1,
            asin: "FIRST-ASIN",
            goodreadsId: "FIRST-GOODREADS",
            lccn: "FIRST-LCCN",
            oclcNumber: "FIRST-OCLC",
            openLibraryId: "FIRST-OL",
            libraryThingId: "FIRST-LT",
            googleBooksId: "FIRST-GOOGLE",
            barnesAndNobleId: "FIRST-BN",
            appleBooksId: "FIRST-APPLE",
            coverImagePath: "First Cover");
        BookMetadataDto second = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "Second Title",
                originalTitle: "Second Original Title",
                description: "Second Description",
                publisher: "Second Publisher",
                pageCount: 200,
                includeReleaseInfo: false,
                includeGenres: false,
                includeTags: false,
                includeLanguage: false),
            format: BookFormat.Paperback,
            edition: "Second Edition",
            volumeNumber: 2,
            asin: "SECOND-ASIN",
            goodreadsId: "SECOND-GOODREADS",
            lccn: "SECOND-LCCN",
            oclcNumber: "SECOND-OCLC",
            openLibraryId: "SECOND-OL",
            libraryThingId: "SECOND-LT",
            googleBooksId: "SECOND-GOOGLE",
            barnesAndNobleId: "SECOND-BN",
            appleBooksId: "SECOND-APPLE",
            coverImagePath: "First Cover");

        // Act
        BookMetadataDto result = MetadataAggregator.Merge(first, second);

        // Assert
        Assert.Equal("First Title", result.Metadata!.Title);
        Assert.Equal("First Original Title", result.Metadata!.OriginalTitle);
        Assert.Equal("First Description", result.Metadata!.Description);
        Assert.Equal("First Publisher", result.Metadata!.Publisher);
        Assert.Equal(100, result.Metadata!.PageCount);
        Assert.Equal(BookFormat.Hardcover, result.Format);
        Assert.Equal("First Edition", result.Edition);
        Assert.Equal(1, result.VolumeNumber);
        Assert.Equal("FIRST-ASIN", result.ASIN);
        Assert.Equal("FIRST-GOODREADS", result.GoodreadsId);
        Assert.Equal("FIRST-LCCN", result.LCCN);
        Assert.Equal("FIRST-OCLC", result.OCLCNumber);
        Assert.Equal("FIRST-OL", result.OpenLibraryId);
        Assert.Equal("FIRST-LT", result.LibraryThingId);
        Assert.Equal("FIRST-GOOGLE", result.GoogleBooksId);
        Assert.Equal("FIRST-BN", result.BarnesAndNobleId);
        Assert.Equal("FIRST-APPLE", result.AppleBooksId);
        Assert.Equal("First Cover", result.CoverImagePath);
    }

    [Fact]
    public void Merge_WhenFirstHasNullScalars_ShouldFallBackToTheSecondValues()
    {
        // Arrange
        BookMetadataDto first = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                includeTitle: false,
                includeOriginalTitle: false,
                includeDescription: false,
                includeReleaseInfo: false,
                includeGenres: false,
                includeTags: false,
                includeLanguage: false,
                includeOriginalLanguage: false,
                includePublisher: false,
                includePageCount: false),
            includeFormat: false,
            includeVolumeNumber: false);
        BookMetadataDto second = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "Second Title",
                description: "Second Description",
                publisher: "Second Publisher",
                pageCount: 200,
                includeReleaseInfo: false,
                includeGenres: false,
                includeTags: false,
                includeLanguage: false),
            includeFormat: false,
            includeVolumeNumber: false);

        // Act
        BookMetadataDto result = MetadataAggregator.Merge(first, second);

        // Assert
        Assert.Equal("Second Title", result.Metadata!.Title);
        Assert.Equal("Second Description", result.Metadata!.Description);
        Assert.Equal("Second Publisher", result.Metadata!.Publisher);
        Assert.Equal(200, result.Metadata!.PageCount);
    }

    [Fact]
    public void Merge_WhenBothHaveNullScalars_ShouldReturnNullScalars()
    {
        // Arrange
        BookMetadataDto first = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                includeTitle: false,
                includeOriginalTitle: false,
                includeDescription: false,
                includeReleaseInfo: false,
                includeGenres: false,
                includeTags: false,
                includeLanguage: false,
                includeOriginalLanguage: false,
                includePublisher: false,
                includePageCount: false),
            includeFormat: false,
            includeVolumeNumber: false,
            coverImagePath: null);
        BookMetadataDto second = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                includeTitle: false,
                includeOriginalTitle: false,
                includeDescription: false,
                includeReleaseInfo: false,
                includeGenres: false,
                includeTags: false,
                includeLanguage: false,
                includeOriginalLanguage: false,
                includePublisher: false,
                includePageCount: false),
            includeFormat: false,
            includeVolumeNumber: false,
            coverImagePath: null);

        // Act
        BookMetadataDto result = MetadataAggregator.Merge(first, second);

        // Assert
        Assert.Null(result.Metadata!.Title);
        Assert.Null(result.Metadata!.Description);
        Assert.Null(result.Metadata!.Publisher);
        Assert.Null(result.Metadata!.PageCount);
        Assert.Null(result.Format);
        Assert.Null(result.Edition);
        Assert.Null(result.VolumeNumber);
        Assert.Null(result.Series);
    }

    [Fact]
    public void Merge_WhenFirstStringValuesAreWhiteSpace_ShouldFallBackToTheSecondValues()
    {
        // Arrange
        BookMetadataDto first = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "   ",
                description: "   ",
                publisher: "   ",
                includeReleaseInfo: false,
                includeGenres: false,
                includeTags: false,
                includeLanguage: false),
            edition: "   ",
            includeFormat: false,
            includeVolumeNumber: false);
        BookMetadataDto second = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "Second Title",
                description: "Second Description",
                publisher: "Second Publisher",
                includeReleaseInfo: false,
                includeGenres: false,
                includeTags: false,
                includeLanguage: false),
            edition: "Second Edition",
            includeFormat: false,
            includeVolumeNumber: false);

        // Act
        BookMetadataDto result = MetadataAggregator.Merge(first, second);

        // Assert
        Assert.Equal("Second Title", result.Metadata!.Title);
        Assert.Equal("Second Description", result.Metadata!.Description);
        Assert.Equal("Second Publisher", result.Metadata!.Publisher);
        Assert.Equal("Second Edition", result.Edition);
    }

    [Fact]
    public void Merge_WhenBothHaveReleaseInfo_ShouldCoalesceEachField()
    {
        // Arrange
        BookMetadataDto first = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "Title",
                releaseInfo: _releaseInfoDtoFixture.Create(originalReleaseDate: new DateOnly(2001, 1, 1), originalReleaseYear: 2001, releaseCountry: ReleaseCountry.US),
                includeGenres: false,
                includeTags: false,
                includeLanguage: false),
            includeFormat: false,
            includeVolumeNumber: false,
            coverImagePath: "First Cover");
        BookMetadataDto second = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "Title",
                releaseInfo: _releaseInfoDtoFixture.Create(reReleaseDate: new DateOnly(2010, 5, 5), reReleaseYear: 2010, releaseCountry: ReleaseCountry.GB, releaseVersion: "2.0"),
                includeGenres: false,
                includeTags: false,
                includeLanguage: false),
            includeFormat: false,
            includeVolumeNumber: false,
            coverImagePath: "First Cover");

        // Act
        BookMetadataDto result = MetadataAggregator.Merge(first, second);

        // Assert
        Assert.Equal(new DateOnly(2001, 1, 1), result.Metadata!.ReleaseInfo!.OriginalReleaseDate);
        Assert.Equal(2001, result.Metadata!.ReleaseInfo.OriginalReleaseYear);
        Assert.Equal(new DateOnly(2010, 5, 5), result.Metadata!.ReleaseInfo.ReReleaseDate);
        Assert.Equal(2010, result.Metadata!.ReleaseInfo.ReReleaseYear);
        Assert.Equal(ReleaseCountry.US, result.Metadata!.ReleaseInfo.ReleaseCountry);
        Assert.Equal("2.0", result.Metadata!.ReleaseInfo.ReleaseVersion);
    }

    [Fact]
    public void Merge_WhenFirstReleaseInfoIsNull_ShouldUseTheSecondReleaseInfo()
    {
        // Arrange
        BookMetadataDto first = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "Title",
                includeReleaseInfo: false,
                includeGenres: false,
                includeTags: false,
                includeLanguage: false),
            includeFormat: false,
            includeVolumeNumber: false,
            coverImagePath: "First Cover");
        BookMetadataDto second = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "Title",
                releaseInfo: _releaseInfoDtoFixture.Create(originalReleaseDate: new DateOnly(2001, 1, 1), originalReleaseYear: 2001),
                includeGenres: false,
                includeTags: false,
                includeLanguage: false),
            includeFormat: false,
            includeVolumeNumber: false,
            coverImagePath: "First Cover");

        // Act
        BookMetadataDto result = MetadataAggregator.Merge(first, second);

        // Assert
        Assert.Equal(new DateOnly(2001, 1, 1), result.Metadata!.ReleaseInfo!.OriginalReleaseDate);
    }

    [Fact]
    public void Merge_WhenBothReleaseInfosAreNull_ShouldReturnNullReleaseInfo()
    {
        // Arrange
        BookMetadataDto first = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "Title",
                includeReleaseInfo: false,
                includeGenres: false,
                includeTags: false,
                includeLanguage: false),
            includeFormat: false,
            includeVolumeNumber: false,
            coverImagePath: "First Cover");
        BookMetadataDto second = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "Title",
                includeReleaseInfo: false,
                includeGenres: false,
                includeTags: false,
                includeLanguage: false),
            includeFormat: false,
            includeVolumeNumber: false,
            coverImagePath: "First Cover");

        // Act
        BookMetadataDto result = MetadataAggregator.Merge(first, second);

        // Assert
        Assert.Null(result.Metadata!.ReleaseInfo);
    }

    [Fact]
    public void Merge_WhenBothHaveGenres_ShouldUnionAndDeDuplicateByName()
    {
        // Arrange
        BookMetadataDto first = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "Title",
                genres: [_genreDtoFixture.Create(name: "Science fiction"), _genreDtoFixture.Create(name: "Space opera")],
                includeReleaseInfo: false,
                includeTags: false,
                includeLanguage: false),
            includeFormat: false,
            includeVolumeNumber: false,
            coverImagePath: "First Cover");
        BookMetadataDto second = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "Title",
                genres: [_genreDtoFixture.Create(name: "Science fiction"), _genreDtoFixture.Create(name: "Fantasy")],
                includeReleaseInfo: false,
                includeTags: false,
                includeLanguage: false),
            includeFormat: false,
            includeVolumeNumber: false,
            coverImagePath: "First Cover");

        // Act
        BookMetadataDto result = MetadataAggregator.Merge(first, second);

        // Assert
        Assert.Equal(3, result.Metadata!.Genres!.Count);
        Assert.Contains(result.Metadata!.Genres, genre => genre.Name == "Science fiction");
        Assert.Contains(result.Metadata!.Genres, genre => genre.Name == "Space opera");
        Assert.Contains(result.Metadata!.Genres, genre => genre.Name == "Fantasy");
    }

    [Fact]
    public void Merge_WhenBothHaveTags_ShouldUnionAndDeDuplicateByName()
    {
        // Arrange
        BookMetadataDto first = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "Title",
                tags: [_tagDtoFixture.Create(name: "Tag A"), _tagDtoFixture.Create(name: "Tag B")],
                includeReleaseInfo: false,
                includeGenres: false,
                includeLanguage: false),
            includeFormat: false,
            includeVolumeNumber: false,
            coverImagePath: "First Cover");
        BookMetadataDto second = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "Title",
                tags: [_tagDtoFixture.Create(name: "Tag A"), _tagDtoFixture.Create(name: "Tag C")],
                includeReleaseInfo: false,
                includeGenres: false,
                includeLanguage: false),
            includeFormat: false,
            includeVolumeNumber: false,
            coverImagePath: "First Cover");

        // Act
        BookMetadataDto result = MetadataAggregator.Merge(first, second);

        // Assert
        Assert.Equal(3, result.Metadata!.Tags!.Count);
        Assert.Contains(result.Metadata!.Tags, tag => tag.Name == "Tag A");
        Assert.Contains(result.Metadata!.Tags, tag => tag.Name == "Tag B");
        Assert.Contains(result.Metadata!.Tags, tag => tag.Name == "Tag C");
    }

    [Fact]
    public void Merge_WhenBothHaveIsbns_ShouldUnionAndDeDuplicateByValue()
    {
        // Arrange
        BookMetadataDto first = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "Title",
                includeReleaseInfo: false,
                includeGenres: false,
                includeTags: false,
                includeLanguage: false),
            isbns: [_isbnDtoFixture.Create(value: "9780306406157", format: IsbnFormat.Isbn13)],
            includeFormat: false,
            includeVolumeNumber: false,
            coverImagePath: "First Cover");
        BookMetadataDto second = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "Title",
                includeReleaseInfo: false,
                includeGenres: false,
                includeTags: false,
                includeLanguage: false),
            isbns: [_isbnDtoFixture.Create(value: "9780306406157", format: IsbnFormat.Isbn13), _isbnDtoFixture.Create(value: "0306406152", format: IsbnFormat.Isbn10)],
            includeFormat: false,
            includeVolumeNumber: false,
            coverImagePath: "First Cover");

        // Act
        BookMetadataDto result = MetadataAggregator.Merge(first, second);

        // Assert
        Assert.Equal(2, result.Isbns!.Count);
        Assert.Contains(result.Isbns, isbn => isbn.Value == "9780306406157");
        Assert.Contains(result.Isbns, isbn => isbn.Value == "0306406152");
    }

    [Fact]
    public void Merge_WhenBothHaveContributors_ShouldUnionAndDeDuplicateByDisplayNameAndRole()
    {
        // Arrange
        BookMetadataDto first = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "Title",
                includeReleaseInfo: false,
                includeGenres: false,
                includeTags: false,
                includeLanguage: false),
            contributors: [_mediaContributorDtoFixture.Create("Author A", MediaContributorRole.Author)],
            includeFormat: false,
            includeVolumeNumber: false,
            coverImagePath: "First Cover");
        BookMetadataDto second = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "Title",
                includeReleaseInfo: false,
                includeGenres: false,
                includeTags: false,
                includeLanguage: false),
            contributors: [_mediaContributorDtoFixture.Create("Author A", MediaContributorRole.Author), _mediaContributorDtoFixture.Create("Translator B", MediaContributorRole.Translator)],
            includeFormat: false,
            includeVolumeNumber: false,
            coverImagePath: "First Cover");

        // Act
        BookMetadataDto result = MetadataAggregator.Merge(first, second);

        // Assert
        Assert.Equal(2, result.Contributors!.Count);
        Assert.Contains(result.Contributors, contributor => contributor.Name!.DisplayName == "Author A");
        Assert.Contains(result.Contributors, contributor => contributor.Name!.DisplayName == "Translator B");
    }

    [Fact]
    public void Merge_WhenBothHaveRatings_ShouldUnionAndDeDuplicateBySource()
    {
        // Arrange
        BookMetadataDto first = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "Title",
                includeReleaseInfo: false,
                includeGenres: false,
                includeTags: false,
                includeLanguage: false),
            ratings: [_bookRatingDtoFixture.Create(value: 8m, maxValue: 10m, source: BookRatingSource.Calibre, voteCount: null)],
            includeFormat: false,
            includeVolumeNumber: false,
            coverImagePath: "First Cover");
        BookMetadataDto second = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "Title",
                includeReleaseInfo: false,
                includeGenres: false,
                includeTags: false,
                includeLanguage: false),
            ratings: [_bookRatingDtoFixture.Create(value: 8m, maxValue: 10m, source: BookRatingSource.Calibre, voteCount: null), _bookRatingDtoFixture.Create(value: 4.2m, maxValue: 5m, source: BookRatingSource.OpenLibrary, voteCount: 100)],
            includeFormat: false,
            includeVolumeNumber: false,
            coverImagePath: "First Cover");

        // Act
        BookMetadataDto result = MetadataAggregator.Merge(first, second);

        // Assert
        Assert.Equal(2, result.Ratings!.Count);
        Assert.Contains(result.Ratings, rating => rating.Source == BookRatingSource.Calibre);
        Assert.Contains(result.Ratings, rating => rating.Source == BookRatingSource.OpenLibrary);
    }

    [Fact]
    public void Merge_WhenOnlyFirstHasCollections_ShouldReturnTheFirstCollections()
    {
        // Arrange
        BookMetadataDto first = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "Title",
                tags: [_tagDtoFixture.Create(name: "Tag A")],
                genres: [_genreDtoFixture.Create(name: "Genre A")],
                includeReleaseInfo: false,
                includeLanguage: false),
            isbns: [_isbnDtoFixture.Create(value: "9780306406157", format: IsbnFormat.Isbn13)],
            contributors: [_mediaContributorDtoFixture.Create("Author A", MediaContributorRole.Author)],
            ratings: [_bookRatingDtoFixture.Create(value: 8m, maxValue: 10m, source: BookRatingSource.Calibre, voteCount: null)],
            includeFormat: false,
            includeVolumeNumber: false,
            coverImagePath: "First Cover");
        BookMetadataDto second = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "Title",
                includeReleaseInfo: false,
                includeGenres: false,
                includeTags: false,
                includeLanguage: false),
            includeFormat: false,
            includeVolumeNumber: false,
            coverImagePath: "First Cover");

        // Act
        BookMetadataDto result = MetadataAggregator.Merge(first, second);

        // Assert
        Assert.Equal("Tag A", Assert.Single(result.Metadata!.Tags!).Name);
        Assert.Equal("Genre A", Assert.Single(result.Metadata!.Genres!).Name);
        Assert.Equal("9780306406157", Assert.Single(result.Isbns!).Value);
        Assert.Equal("Author A", Assert.Single(result.Contributors!).Name!.DisplayName);
        Assert.Equal(BookRatingSource.Calibre, Assert.Single(result.Ratings!).Source);
    }

    [Fact]
    public void Merge_WhenOnlySecondHasCollections_ShouldReturnTheSecondCollections()
    {
        // Arrange
        BookMetadataDto first = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "Title",
                includeReleaseInfo: false,
                includeGenres: false,
                includeTags: false,
                includeLanguage: false),
            includeFormat: false,
            includeVolumeNumber: false,
            coverImagePath: "First Cover");
        BookMetadataDto second = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "Title",
                tags: [_tagDtoFixture.Create(name: "Tag B")],
                genres: [_genreDtoFixture.Create(name: "Genre B")],
                includeReleaseInfo: false,
                includeLanguage: false),
            isbns: [_isbnDtoFixture.Create(value: "0306406152", format: IsbnFormat.Isbn10)],
            contributors: [_mediaContributorDtoFixture.Create("Author B", MediaContributorRole.Author)],
            ratings: [_bookRatingDtoFixture.Create(value: 4.2m, maxValue: 5m, source: BookRatingSource.OpenLibrary, voteCount: 100)],
            includeFormat: false,
            includeVolumeNumber: false,
            coverImagePath: "First Cover");

        // Act
        BookMetadataDto result = MetadataAggregator.Merge(first, second);

        // Assert
        Assert.Equal("Tag B", Assert.Single(result.Metadata!.Tags!).Name);
        Assert.Equal("Genre B", Assert.Single(result.Metadata!.Genres!).Name);
        Assert.Equal("0306406152", Assert.Single(result.Isbns!).Value);
        Assert.Equal("Author B", Assert.Single(result.Contributors!).Name!.DisplayName);
        Assert.Equal(BookRatingSource.OpenLibrary, Assert.Single(result.Ratings!).Source);
    }

    [Fact]
    public void Merge_WhenBothHaveNullCollections_ShouldReturnNullCollections()
    {
        // Arrange
        BookMetadataDto first = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "Title",
                includeReleaseInfo: false,
                includeGenres: false,
                includeTags: false,
                includeLanguage: false),
            includeFormat: false,
            includeVolumeNumber: false,
            coverImagePath: "First Cover");
        BookMetadataDto second = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "Title",
                includeReleaseInfo: false,
                includeGenres: false,
                includeTags: false,
                includeLanguage: false),
            includeFormat: false,
            includeVolumeNumber: false,
            coverImagePath: "First Cover");

        // Act
        BookMetadataDto result = MetadataAggregator.Merge(first, second);

        // Assert
        Assert.Null(result.Metadata!.Genres);
        Assert.Null(result.Metadata!.Tags);
        Assert.Null(result.Isbns);
        Assert.Null(result.Contributors);
        Assert.Null(result.Ratings);
    }

    [Fact]
    public void Merge_WhenBothHaveLanguages_ShouldKeepTheFirstLanguage()
    {
        // Arrange
        BookMetadataDto first = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "Title",
                language: _languageInfoDtoFixture.Create(languageCode: "en", languageName: "English", nativeName: "English"),
                includeReleaseInfo: false,
                includeGenres: false,
                includeTags: false),
            includeFormat: false,
            includeVolumeNumber: false,
            coverImagePath: "First Cover");
        BookMetadataDto second = _bookMetadataDtoFixture.Create(
            metadata: _writtenContentMetadataDtoFixture.Create(
                title: "Title",
                language: _languageInfoDtoFixture.Create(languageCode: "de", languageName: "German", nativeName: "Deutsch"),
                includeReleaseInfo: false,
                includeGenres: false,
                includeTags: false),
            includeFormat: false,
            includeVolumeNumber: false,
            coverImagePath: "First Cover");

        // Act
        BookMetadataDto result = MetadataAggregator.Merge(first, second);

        // Assert
        Assert.Equal("en", result.Metadata!.Language!.LanguageCode);
    }

    [Fact]
    public void Merge_WhenBothWrittenContentMetadataAreNull_ShouldReturnNullWrittenContentMetadata()
    {
        // Arrange
        BookMetadataDto first = _bookMetadataDtoFixture.Create(includeMetadata: false);
        BookMetadataDto second = _bookMetadataDtoFixture.Create(includeMetadata: false);

        // Act
        BookMetadataDto result = MetadataAggregator.Merge(first, second);

        // Assert
        Assert.Null(result.Metadata);
    }

    [Theory]
    [InlineData(true)] // The first written content metadata is null.
    [InlineData(false)] // The second written content metadata is null.
    public void Merge_WhenOneWrittenContentMetadataIsNull_ShouldReturnTheOtherWrittenContentMetadata(bool isFirstMetadataNull)
    {
        // Arrange
        WrittenContentMetadataDto presentMetadata = _writtenContentMetadataDtoFixture.Create(
            title: "Present Title",
            genres: [_genreDtoFixture.Create(name: "Fantasy"), _genreDtoFixture.Create(name: "Science fiction")]);
        BookMetadataDto first = isFirstMetadataNull
            ? _bookMetadataDtoFixture.Create(includeMetadata: false)
            : _bookMetadataDtoFixture.Create(metadata: presentMetadata);
        BookMetadataDto second = isFirstMetadataNull
            ? _bookMetadataDtoFixture.Create(metadata: presentMetadata)
            : _bookMetadataDtoFixture.Create(includeMetadata: false);

        // Act
        BookMetadataDto result = MetadataAggregator.Merge(first, second);

        // Assert
        Assert.NotNull(result.Metadata);
        Assert.Equal(presentMetadata.Title, result.Metadata.Title);
        Assert.NotNull(result.Metadata.Genres);
        Assert.Equal(2, result.Metadata.Genres.Count);
        Assert.Contains(result.Metadata.Genres, genre => genre.Name == "Fantasy");
        Assert.Contains(result.Metadata.Genres, genre => genre.Name == "Science fiction");
    }
}
