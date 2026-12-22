using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Ana menü: düğmeler ve skor yazıları
public class ButtonManager : MonoBehaviour
{
    public Text bestText;
    public Text lastText;

    void Start()
    {
        int best = PlayerPrefs.GetInt("HighScore", 0);
        bestText.text = "BEST: " + best;

        // daha önce oynandıysa son skoru da göster
        if (PlayerPrefs.HasKey("LastScore"))
        {
            lastText.text = "LAST: " + PlayerPrefs.GetInt("LastScore", 0);
        }
        else
        {
            lastText.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            startGame();
        }
    }

    public void startGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void quitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
