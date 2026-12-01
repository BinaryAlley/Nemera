#region ========================================================================= USING =====================================================================================
using Nemera.Application.Common.Mapping.MediaLibrary.WrittenContentLibrary.Common;
using Nemera.Contracts.DTO.MediaLibrary.WrittenContentLibrary.BookLibrary;
using Nemera.Domain.Common.Primitives;
using Nemera.Domain.Core.BoundedContexts.WrittenContentLibraryBoundedContext.BookLibraryAggregate;
using Nemera.Domain.Core.BoundedContexts.WrittenContentLibraryBoundedContext.BookLibraryAggregate.Entities;
using Nemera.Domain.Core.BoundedContexts.WrittenContentLibraryBoundedContext.BookLibraryAggregate.ValueObjects;
using Nemera.Domain.SharedKernel.Common.Enums.BookLibrary;
using Nemera.Domain.SharedKernel.Common.Enums.Common;
using System.Collections.Generic;
using System.Linq;
using ApplicationErrors = Nemera.Application.Common.Errors.Errors;
#endregion

namespace Nemera.Application.Common.Mapping.MediaLibrary.WrittenContentLibrary.BookLibrary.Books;

/// <summary>
/// Extension methods for applying <see cref="BookMetadataDto"/> to <see cref="Book"/>.
/// </summary>
public static class BookMetadataDtoMapping
{
    /// <summary>
    /// Applies the metadata of <paramref name="metadata"/> to <paramref name="book"/>.
    /// </summary>
    /// <param name="book">The domain book to which the metadata is applied.</param>
    /// <param name="metadata">The metadata to be applied.</param>
    /// <returns>An <see cref="Result{TValue}"/> representing either a successful operation, or an error.</returns>
    public static Result<Success> ApplyMetadata(this Book book, BookMetadataDto metadata)
    {
        if (metadata.Metadata is null)
            return ApplicationErrors.Metadata.MetadataCannotBeNull;

        Result<WrittenContentMetadata> writtenContentMetadataResult = metadata.Metadata.ToDomainValueObject();
        if (writtenContentMetadataResult.IsFailure)
            return writtenContentMetadataResult.Errors;

        List<Result<Isbn>> domainIsbnsResult = metadata.Isbns is not null
            ? [.. metadata.Isbns.Where(isbn => isbn.Value is not null && isbn.Format is not null).Select(isbn => Isbn.Create(isbn.Value!, (IsbnFormat)(int)isbn.Format!.Value))]
            : [];
        List<Error> isbnsErrors = [.. domainIsbnsResult.Where(isbnResult => isbnResult.IsFailure).SelectMany(isbnResult => isbnResult.Errors)];
        if (isbnsErrors.Count != 0)
            return isbnsErrors;

        List<Result<BookRating>> domainRatingsResult = metadata.Ratings is not null
            ? [.. metadata.Ratings.Where(rating => rating.Value is not null && rating.MaxValue is not null).Select(rating => BookRating.Create(
                    rating.Value!.Value,
                    rating.MaxValue!.Value,
                    Optional<BookRatingSource>.FromNullable((BookRatingSource?)(rating.Source is null ? null : (BookRatingSource)(int)rating.Source.Value)),
                    Optional<int>.FromNullable(rating.VoteCount)
                ))]
            : [];
        List<Error> ratingsErrors = [.. domainRatingsResult.Where(ratingResult => ratingResult.IsFailure).SelectMany(ratingResult => ratingResult.Errors)];
        if (ratingsErrors.Count != 0)
            return ratingsErrors;

        book.ApplyEnrichedMetadata(
            writtenContentMetadataResult.Value,
            Optional<BookFormat>.FromNullable(metadata.Format.HasValue ? (BookFormat)(int)metadata.Format.Value : (BookFormat?)null),
            Optional<string>.FromNullable(metadata.Edition),
            Optional<float>.FromNullable(metadata.VolumeNumber),
            Optional<BookSeries>.None(),
            Optional<string>.FromNullable(metadata.ASIN),
            Optional<string>.FromNullable(metadata.GoodreadsId),
            Optional<string>.FromNullable(metadata.LCCN),
            Optional<string>.FromNullable(metadata.OCLCNumber),
            Optional<string>.FromNullable(metadata.OpenLibraryId),
            Optional<string>.FromNullable(metadata.LibraryThingId),
            Optional<string>.FromNullable(metadata.GoogleBooksId),
            Optional<string>.FromNullable(metadata.BarnesAndNobleId),
            Optional<string>.FromNullable(metadata.AppleBooksId),
            [.. domainIsbnsResult.Select(isbnResult => isbnResult.Value)],
            [.. domainRatingsResult.Select(ratingResult => ratingResult.Value)]
        );

        return Result.Success;
    }
}
