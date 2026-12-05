using UnityEngine;

public class DistanceZone : MonoBehaviour
{
    public Transform user;
    public Transform target;

    void Start()
    {
        // 1. Считаем расстояние
        float distance = Vector3.Distance(user.position, target.position);

        // 2. Определяем зону через switch с диапазонами
        string zone = distance switch
        {
            < 1f => "too close",
            < 3f => "near",
            < 10f => "mid",
            _ => "far"
        };

        // 3. Выводим расстояние и зону
        Debug.Log("Distance: " + distance + ", zone: " + zone);

        // 4. Проверка на предупреждение
        if (zone == "too close")
        {
            Debug.Log("Warning: object is too close!");
        }
    }
}
