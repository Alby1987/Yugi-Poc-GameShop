namespace Yugi_Poc_GameShop.Model
{
    internal class Statistics
    {
        internal byte Volume { get; set; }
        internal VideoMode VideoMode { get; set; }
        internal ushort TotalCards { get; set; }
        internal ushort Wins { get; set; }
        internal ushort Losses { get; set; }
        internal ushort Draws { get; set; }
        internal LastGame YKLastGame { get; set; }
        internal LastGame JLastGame { get; set; }
        internal ushort YKStreak { get; set; }
        internal ushort JStreak { get; set; }
        internal bool JStarted { get; set; }
        internal ushort JInternalLevel { get; set; }
        internal ushort JLevel { get; set; }
        internal bool JPreviousGamesCards { get; set; }
        internal bool JForbiddenCards { get; set; }
    }

    public enum VideoMode
    {
        Windowed,
        FullScreen16Bit = 16,
        FullScreen24Bit = 24,
        FullScreen32Bit = 32
    }

    public enum LastGame
    {
        Unplayed,
        Won,
        Lost
    }
}
