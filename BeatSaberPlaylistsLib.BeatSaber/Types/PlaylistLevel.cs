using System.Collections.Generic;

namespace BeatSaberPlaylistsLib.Types
{
    /// <summary>
    /// Represents a song in a <see cref="PlaylistLevelPack"/>.
    /// </summary>
    public class PlaylistLevel : BeatmapLevel
    {
        /// <summary>
        /// The <see cref="IPlaylistSong"/> associated with this level.
        /// </summary>
        public IPlaylistSong playlistSong { get; }

        internal PlaylistLevel(IPlaylistSong playlistSong, BeatmapLevel beatmapLevel)
            : base(beatmapLevel.version, beatmapLevel.hasPrecalculatedData, beatmapLevel.levelID, beatmapLevel.songName, beatmapLevel.songSubName, beatmapLevel.songAuthorName, beatmapLevel.allMappers, beatmapLevel.allLighters, beatmapLevel.beatsPerMinute, beatmapLevel.integratedLufs, beatmapLevel.songTimeOffset, beatmapLevel.previewStartTime, beatmapLevel.previewDuration, beatmapLevel.songDuration, beatmapLevel.contentRating, beatmapLevel.previewMediaData, (Dictionary<(GameplayType, BeatmapCharacteristic, BeatmapDifficulty), BeatmapBasicData>)beatmapLevel.gameplayTypeBeatmapBasicData)
        {
            this.playlistSong = playlistSong;
        }
    }
}
