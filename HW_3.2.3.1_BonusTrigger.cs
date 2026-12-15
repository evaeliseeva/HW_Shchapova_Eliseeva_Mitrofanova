using UnityEngine;

namespace Objects
{
    public class Task3_BonusTrigger : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(1);
            }
            Destroy(gameObject);
        }
    }
}
