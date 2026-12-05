using UnityEngine;

public class ControllerState : MonoBehaviour
{
    public Renderer indicator;
    public int mode = 2;

    void Start()
    {
        // 1. Получаем имя состояния по числу mode
        string name = mode switch
        {
            0 => "Idle",
            1 => "Tracking",
            2 => "Menu",
            3 => "Paused",
            _ => "Unknown" // _ означает "во всех остальных случаях"
        };

        // 2. Получаем цвет по числу mode
        Color color = mode switch
        {
            0 => Color.gray,
            1 => Color.blue,
            2 => Color.yellow,
            3 => Color.red,
            _ => Color.black
        };

        // 3. Красим индикатор (если он задан)
        if (indicator != null)
        {
            indicator.material.color = color;
        }

        // 4. Выводим в консоль
        Debug.Log("Mode: " + name);
    }
}
