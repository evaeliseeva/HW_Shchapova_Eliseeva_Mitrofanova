using UnityEngine;

namespace Prefab
{
    public class Task2_SpawnRandom : MonoBehaviour
    {
        public GameObject coinPrefab;
        int count = 10;

        void Start()
        {
            for (int i = 0; i < count; i++)
            {
                Vector3 randomPos = new Vector3(
                    Random.Range(-5f, 5f),
                    1f,
                    Random.Range(-5f, 5f)
                );

                Instantiate(coinPrefab, randomPos, Quaternion.identity);
            }

            Debug.Log("Spawned coins: " + count);
        }
    }
}
