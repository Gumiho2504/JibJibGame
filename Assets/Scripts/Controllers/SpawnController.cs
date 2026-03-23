
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.U2D.IK;
namespace JibJibGame.Controllers
{

    public class SpawnController : MonoBehaviour
    {

        [SerializeField] private GameObject coinPrefab;
        [SerializeField] private GameObject obstaclePrefab;
        [SerializeField] private float spawnRate = 2f;
        [SerializeField] float xRange = 10f;
        [SerializeField] private Transform spawnPoint;
        private float time = 0;
        private void Start()
        {

            time = spawnRate;
            StartCoroutine(SpawnObstacle());
        }
        private void Update()
        {
            time -= Time.deltaTime;
            if (time <= 0)
            {
                time = spawnRate;
                float xPos = Random.Range(-xRange, xRange);
                Vector2 spawnPos = new Vector2(xPos, spawnPoint.position.y);
                GameObject coin = Instantiate(coinPrefab, spawnPos, Quaternion.identity);
            }
        }
        IEnumerator SpawnObstacle()
        {
            while (true)
            {

                float xPos = Random.Range(-xRange, xRange);
                Vector2 spawnPos = new Vector2(xPos, spawnPoint.position.y);
                GameObject obstacle = Instantiate(obstaclePrefab, spawnPos, Quaternion.identity);
                yield return new WaitForSeconds(2);
            }

        }

    }

}