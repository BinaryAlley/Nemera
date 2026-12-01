#region ========================================================================= USING =====================================================================================
using Nemera.Contracts.DTO.MediaLibrary.AudioLibrary.MusicLibrary;
using Nemera.Infrastructure.Common.Metadata;
#endregion

namespace Nemera.Infrastructure.Core.MediaLibrary.AudioLibrary.MusicLibrary.Metadata;

/// <summary>
/// Merges the music metadata returned by multiple metadata providers into a single metadata, giving priority to the first provider that provides a value for each field.
/// </summary>
internal static class MusicMetadataAggregator
{
    /// <summary>
    /// Merges <paramref name="first"/> with <paramref name="second"/>, keeping the first non-empty value of each scalar field, and the union of the collection fields.
    /// </summary>
    /// <param name="first">The first artist metadata to merge, whose values have priority.</param>
    /// <param name="second">The second artist metadata, filling the fields that the first metadata lacks.</param>
    /// <returns>The merged artist metadata.</returns>
    public static ArtistMetadataDto Merge(ArtistMetadataDto first, ArtistMetadataDto second)
    {
        return new ArtistMetadataDto(
            MetadataMerge.First(first.Name, second.Name),
            MetadataMerge.First(first.SortName, second.SortName),
            MetadataMerge.First(first.Disambiguation, second.Disambiguation),
            MetadataMerge.First(first.Type, second.Type),
            MetadataMerge.First(first.Gender, second.Gender),
            MetadataMerge.First(first.Country, second.Country),
            MetadataMerge.First(first.Area, second.Area),
            MetadataMerge.First(first.BeginArea, second.BeginArea),
            MetadataMerge.First(first.EndArea, second.EndArea),
            MetadataMerge.First(first.LifeSpanBegin, second.LifeSpanBegin),
            MetadataMerge.First(first.LifeSpanEnd, second.LifeSpanEnd),
            first.IsEnded || second.IsEnded,
            MetadataMerge.First(first.Website, second.Website),
            MetadataMerge.First(first.MusicBrainzArtistId, second.MusicBrainzArtistId),
            MetadataMerge.Union(first.Ipis, second.Ipis, ipi => ipi),
            MetadataMerge.Union(first.Isnis, second.Isnis, isni => isni),
            MetadataMerge.Union(first.Aliases, second.Aliases, alias => alias.Name),
            MetadataMerge.Union(first.Genres, second.Genres, genre => genre.Name),
            MetadataMerge.Union(first.Tags, second.Tags, tag => tag.Name),
            MetadataMerge.Union(first.Ratings, second.Ratings, rating => rating.Source?.ToString()),
            MetadataMerge.Union(first.Contributors, second.Contributors, contributor => $"{contributor.Name?.DisplayName}|{contributor.Role}"));
    }

    /// <summary>
    /// Merges <paramref name="first"/> with <paramref name="second"/>, keeping the first non-empty value of each scalar field, and the union of the collection fields.
    /// </summary>
    /// <param name="first">The first album metadata to merge, whose values have priority.</param>
    /// <param name="second">The second album metadata, filling the fields that the first metadata lacks.</param>
    /// <returns>The merged album metadata.</returns>
    public static AlbumMetadataDto Merge(AlbumMetadataDto first, AlbumMetadataDto second)
    {
        return new AlbumMetadataDto(
            MetadataMerge.First(first.Title, second.Title),
            MetadataMerge.First(first.OriginalTitle, second.OriginalTitle),
            MetadataMerge.First(first.Description, second.Description),
            MetadataMerge.First(first.Disambiguation, second.Disambiguation),
            MetadataMerge.MergeReleaseInfo(first.ReleaseInfo, second.ReleaseInfo),
            MetadataMerge.First(first.Language, second.Language),
            MetadataMerge.First(first.OriginalLanguage, second.OriginalLanguage),
            MetadataMerge.Union(first.Tags, second.Tags, tag => tag.Name),
            MetadataMerge.Union(first.Genres, second.Genres, genre => genre.Name),
            MetadataMerge.First(first.Script, second.Script),
            first.ReleaseTypes is { Count: > 0 } ? first.ReleaseTypes : second.ReleaseTypes,
            MetadataMerge.First(first.ReleaseStatus, second.ReleaseStatus),
            MetadataMerge.First(first.MediaFormat, second.MediaFormat),
            MetadataMerge.First(first.Packaging, second.Packaging),
            MetadataMerge.First(first.TotalDiscs, second.TotalDiscs),
            MetadataMerge.First(first.TotalTracks, second.TotalTracks),
            MetadataMerge.First(first.Barcode, second.Barcode),
            MetadataMerge.Union(first.CatalogNumbers, second.CatalogNumbers, catalogNumber => catalogNumber),
            MetadataMerge.First(first.Label, second.Label),
            MetadataMerge.First(first.ASIN, second.ASIN),
            MetadataMerge.First(first.MusicBrainzReleaseId, second.MusicBrainzReleaseId),
            MetadataMerge.First(first.MusicBrainzReleaseGroupId, second.MusicBrainzReleaseGroupId),
            MetadataMerge.First(first.MusicBrainzReleaseArtistId, second.MusicBrainzReleaseArtistId),
            MetadataMerge.Union(first.Contributors, second.Contributors, contributor => $"{contributor.Name?.DisplayName}|{contributor.Role}"),
            MetadataMerge.Union(first.Ratings, second.Ratings, rating => rating.Source?.ToString()),
            MetadataMerge.First(first.ReleaseTitle, second.ReleaseTitle));
    }

    /// <summary>
    /// Merges <paramref name="first"/> with <paramref name="second"/>, keeping the first non-empty value of each scalar field, and the union of the collection fields.
    /// </summary>
    /// <param name="first">The first audio metadata to merge, whose values have priority.</param>
    /// <param name="second">The second audio metadata, filling the fields that the first metadata lacks.</param>
    /// <returns>The merged audio metadata.</returns>
    public static AudioMetadataDto Merge(AudioMetadataDto first, AudioMetadataDto second)
    {
        return new AudioMetadataDto(
            MetadataMerge.First(first.Title, second.Title),
            MetadataMerge.First(first.OriginalTitle, second.OriginalTitle),
            MetadataMerge.First(first.Description, second.Description),
            MetadataMerge.First(first.Disambiguation, second.Disambiguation),
            MetadataMerge.MergeReleaseInfo(first.ReleaseInfo, second.ReleaseInfo),
            MetadataMerge.First(first.Language, second.Language),
            MetadataMerge.First(first.OriginalLanguage, second.OriginalLanguage),
            MetadataMerge.Union(first.Tags, second.Tags, tag => tag.Name),
            MetadataMerge.Union(first.Genres, second.Genres, genre => genre.Name),
            MetadataMerge.First(first.Script, second.Script),
            MetadataMerge.First(first.Key, second.Key),
            MetadataMerge.First(first.Bpm, second.Bpm),
            first.IsVideo || second.IsVideo,
            MetadataMerge.First(first.Work, second.Work),
            MetadataMerge.Union(first.Isrcs, second.Isrcs, isrc => isrc.Value),
            MetadataMerge.Union(first.Moods, second.Moods, mood => mood.Name),
            MetadataMerge.First(first.DurationInSeconds, second.DurationInSeconds),
            MetadataMerge.First(first.SampleRate, second.SampleRate),
            MetadataMerge.First(first.Channels, second.Channels),
            MetadataMerge.First(first.BitDepth, second.BitDepth),
            MetadataMerge.First(first.AudioCodec, second.AudioCodec),
            MetadataMerge.First(first.Container, second.Container),
            MetadataMerge.First(first.Bitrate, second.Bitrate),
            MetadataMerge.First(first.MusicBrainzRecordingId, second.MusicBrainzRecordingId),
            MetadataMerge.First(first.MusicBrainzTrackId, second.MusicBrainzTrackId),
            MetadataMerge.Union(first.Contributors, second.Contributors, contributor => $"{contributor.Name?.DisplayName}|{contributor.Role}"),
            MetadataMerge.Union(first.Ratings, second.Ratings, rating => rating.Source?.ToString()));
    }
}
