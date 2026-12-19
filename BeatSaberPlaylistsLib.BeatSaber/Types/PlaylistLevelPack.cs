using System.Text.RegularExpressions;

namespace BeatSaberPlaylistsLib.Types
{
    /// <summary>
    /// Represents a playlist-based level pack.
    /// </summary>
    public class PlaylistLevelPack : BeatmapLevelPack
    {
        /// <summary>
        /// The playlist associated with this collection of levels.
        /// </summary>
        public IPlaylist playlist { get; }

        internal PlaylistLevelPack(IPlaylist playlist)
            : base(playlist.ID, Regex.Replace(playlist.Title, @"\t|\n|\r", " "), Regex.Replace(playlist.Title, @"\t|\n|\r", " "), null, null, PackBuyOption.Default, playlist.BeatmapLevels, PlayerSensitivityFlag.Unknown)
        {
            this.playlist = playlist;
        }
    }
}
