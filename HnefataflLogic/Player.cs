namespace HnefataflLogic
{
    public enum Player
    {
        None,
        Attacker,
        Defender
    }

    public static class PlayerExtensions
    {
        public static Player Opponent(this Player player)
        {
            return player switch
            {
                Player.Attacker => Player.Defender,
                Player.Defender => Player.Attacker,
                _ => Player.None,
            };
        }
    }
}
