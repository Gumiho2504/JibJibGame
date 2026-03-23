using JibJibGame.EventBus;

namespace JibJibGame.Events
{
    public struct CoinSelectedEvent : IEvent
    {
        public int Coin { get; private set; }

        public CoinSelectedEvent(int coin) => Coin = coin;


    }
}