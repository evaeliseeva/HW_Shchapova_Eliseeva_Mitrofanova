using UnityEngine;

namespace Prefab
{
    public class Task6_SpawnFallDestroy : MonoBehaviour
    {
        public GameObject coinPrefab;
        int spawnedCount = 8;

        float timer = 0f;
        float interval = 1f;

        void Start()
        {
            for (int i = 0; i < spawnedCount; i++)
            {
                Vector3 randomPos = new Vector3(
                    Random.Range(-4f, 4f),
                    6f,
                    Random.Range(-4f, 4f)
                );

                Instantiate(coinPrefab, randomPos, Quaternion.identity);
            }
        }

        void Update()
        {
            timer += Time.deltaTime;

            if (timer >= interval)
            {
                timer = 0f;

                int activeCoins = FindObjectsByType<Collider>(FindObjectsSortMode.None).Length;
                Debug.Log("Coins on scene: " + activeCoins);
            }
        }
    }
}
