using UnityEngine;
using System.Collections;

namespace Objects
{
    public class Task4_Spawner : MonoBehaviour
    {
        public GameObject bonusPrefab;
        Coroutine spawnRoutine;

        void Start()
        {
            spawnRoutine = StartCoroutine(SpawnWave());
            StartCoroutine(StopAfter());
        }

        IEnumerator SpawnWave()
        {
            while (true)
            {
                Vector3 randomPos = new Vector3(
                    Random.Range(-4f, 4f),
                    5f,
                    Random.Range(-4f, 4f)
                );

                Instantiate(bonusPrefab, randomPos, Quaternion.identity);
                yield return new WaitForSeconds(2f);
            }
        }

        IEnumerator StopAfter()
        {
            yield return new WaitForSeconds(10f);
            if (spawnRoutine != null)
            {
                StopCoroutine(spawnRoutine);
                Debug.Log("Spawning stopped after 10 sec");
            }
        }
    }
}
