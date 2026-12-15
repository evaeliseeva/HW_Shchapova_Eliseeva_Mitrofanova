using UnityEngine;

namespace Objects
{
    public class Task2_Trap : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.name == "Player")
            {
                Debug.Log("Trap!");
                Destroy(other.gameObject);
            }
        }
    }
}
