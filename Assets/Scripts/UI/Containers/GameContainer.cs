using System;
using JibJibGame.EventBus;
using JibJibGame.Events;
using UnityEngine;
using UnityEngine.UI;

namespace JIbJibGame.UI
{
    public class GameContainer : MonoBehaviour
    {
        [SerializeField] private Text timeText;
        [SerializeField] private Text coinText;


        private void OnEnable()
        {
            Bus<CoinChangedEvent>.OnEvent += OnCoinChanged;
        }
        private void OnDisable()
        {
            Bus<CoinChangedEvent>.OnEvent -= OnCoinChanged;
        }

        private void OnCoinChanged(CoinChangedEvent evt)
        {
            coinText.text = evt.Coin.ToString();
        }
    }
}