using UnityEngine;

namespace Objects
{
    public class Task3_HUD : MonoBehaviour
    {
        void Start()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnScoreChanged += OnScoreChanged;
            }
        }

        void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnScoreChanged -= OnScoreChanged;
            }
        }

        void OnScoreChanged(int newScore)
        {
            Debug.Log($"Score: {newScore}");
        }
    }
}
