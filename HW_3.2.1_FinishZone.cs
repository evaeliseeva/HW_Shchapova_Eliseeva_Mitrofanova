using UnityEngine;

namespace Objects
{
    public class Task1_FinishZone : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.name == "Ball")
            {
                Debug.Log("Level complete!");
                Destroy(other.gameObject);
            }
        }
    }
}
