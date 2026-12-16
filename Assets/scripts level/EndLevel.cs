using UnityEngine;

public class LevelFinish : MonoBehaviour
{
    [Header("Текст, который появится на экране")]
    public string winMessage = "Уровень завершён!";

    private bool isFinished = false;

    private void OnTriggerEnter(Collider other)
    {
        TryFinish(other.gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        TryFinish(collision.gameObject);
    }

    private void TryFinish(GameObject obj)
    {
        PlayerControls player = obj.GetComponentInParent<PlayerControls>();

        if (!isFinished && player != null)
        {
            isFinished = true;
            Debug.Log(winMessage);

            // Останавливаем управление игроком и возвращаем курсор мыши
            player.enabled = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    // Встроенная отрисовка надписи прямо поверх экрана (не требует настройки UI Canvas)
    private void OnGUI()
    {
        if (isFinished)
        {
            // Настраиваем стиль текста (крупный белый шрифт по центру)
            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.fontSize = 48;
            style.fontStyle = FontStyle.Bold;
            style.alignment = TextAnchor.MiddleCenter;
            style.normal.textColor = Color.white;

            // Рисуем тёмную подложку и текст по центру экрана
            GUI.Box(new Rect(Screen.width / 2 - 250, Screen.height / 2 - 60, 500, 120), "");
            GUI.Label(new Rect(Screen.width / 2 - 250, Screen.height / 2 - 60, 500, 120), winMessage, style);
        }
    }
}

