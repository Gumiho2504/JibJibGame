using System;
using JibJibGame.EventBus;
using JibJibGame.Events;
using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    [field: SerializeField] public float GameTime { get; private set; } = 60f;
    [SerializeField] private int startCoin = 0;
    [SerializeField] private Text timeText;
    private float time = 0f;
    private int colletedCoin = 1;

    private void OnEnable()
    {
        Bus<CoinSelectedEvent>.OnEvent += OnCoinCollected;
    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        time = GameTime;
        colletedCoin = startCoin;
        Bus<CoinChangedEvent>.Raise(new CoinChangedEvent(colletedCoin));
    }

    private void Update()
    {
        if (time <= 0) return;
        time -= Time.deltaTime;

        timeText.text = Mathf.RoundToInt(time).ToString() + "s"; //time.ToString();
    }


    private void OnDisable()
    {
        Bus<CoinSelectedEvent>.OnEvent -= OnCoinCollected;
    }
    private void OnCoinCollected(CoinSelectedEvent evt)
    {
        colletedCoin += evt.Coin;
        Bus<CoinChangedEvent>.Raise(new CoinChangedEvent(colletedCoin));
    }



}
