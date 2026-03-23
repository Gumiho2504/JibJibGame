using JibJibGame.EventBus;
using JibJibGame.Events;
using UnityEngine;

public class PlayerCollisionHandler : MonoBehaviour
{
    private const string COIN = "Coin";
    private const string OBSTACLE = "Obstacle";
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == COIN)
        {
            Destroy(other.gameObject);
            Bus<CoinSelectedEvent>.Raise(new CoinSelectedEvent(1));
        }
        else if (other.tag == OBSTACLE)
        {
            Destroy(gameObject);
        }
    }
}
