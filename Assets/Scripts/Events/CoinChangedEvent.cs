using JibJibGame.EventBus;

namespace JibJibGame.Events
{
    public class CoinChangedEvent : IEvent
    {
        public int Coin { get; set; }
        public CoinChangedEvent(int coin) => Coin = coin;
    }
}