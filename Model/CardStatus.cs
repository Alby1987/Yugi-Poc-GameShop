namespace Yugi_Poc_GameShop.Model
{
    internal class CardStatus
    {
        internal byte MainDeck { get; set; }
        internal byte SideDeck { get; set; }
        internal byte FusionDeck { get; set; }
        internal bool IsSeen { get; set; }

        internal CardStatus(byte mainDeck, byte sideDeck, byte fusionDeck, bool isSeen)
        {
            MainDeck = mainDeck;
            SideDeck = sideDeck;
            FusionDeck = fusionDeck;
            IsSeen = isSeen;
        }
    }
}
