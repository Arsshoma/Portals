using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelFinish : MonoBehaviour
{
    [Header("Текст, который появится на экране")]
    public string winMessage = "Уровень завершён!";

    [Header("Название сцены меню")]
    public string menuSceneName = "gamemenu";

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

    private void OnGUI()
    {
        if (isFinished)
        {
            GUIStyle titleStyle = new GUIStyle(GUI.skin.label);
            titleStyle.fontSize = 44;
            titleStyle.fontStyle = FontStyle.Bold;
            titleStyle.alignment = TextAnchor.MiddleCenter;
            titleStyle.normal.textColor = Color.white;

            GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
            buttonStyle.fontSize = 26;
            buttonStyle.fontStyle = FontStyle.Bold;

            float boxWidth = 500;
            float boxHeight = 200;
            float boxX = Screen.width / 2 - boxWidth / 2;
            float boxY = Screen.height / 2 - boxHeight / 2;

            GUI.Box(new Rect(boxX, boxY, boxWidth, boxHeight), "");
            GUI.Label(new Rect(boxX, boxY + 20, boxWidth, 80), winMessage, titleStyle);

            if (GUI.Button(new Rect(boxX + 125, boxY + 115, 250, 55), "Выйти в меню", buttonStyle))
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(menuSceneName);
            }
        }
    }
}


