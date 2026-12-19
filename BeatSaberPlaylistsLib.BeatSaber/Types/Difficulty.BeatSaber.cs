using Newtonsoft.Json;

namespace BeatSaberPlaylistsLib.Types
{

    /// <summary>
    /// A beatmap difficulty
    /// </summary>
    public partial struct Difficulty
    {
        /// <summary>
        /// Beat Saber's <see cref="BeatSaber.BeatmapDifficulty"/> value.
        /// Returns the int '99' if an invalid difficulty is set.
        /// </summary>
        [JsonIgnore]
        public BeatmapDifficulty BeatmapDifficulty
        {
            get => (BeatmapDifficulty)DifficultyValue;
            set
            {
                Name = value.ToString();
            }
        }
    }
}
