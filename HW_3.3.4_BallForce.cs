using UnityEngine;

namespace Prefab
{
    public class Task4_BallForce : MonoBehaviour
    {
        Rigidbody rb;

        void Start()
        {
            rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddForce(Vector3.up * 8f, ForceMode.Impulse);
            }
        }

        void FixedUpdate()
        {
            if (transform.position.y < -2f)
            {
                Debug.Log("Ball fell");
            }
        }
    }
}
