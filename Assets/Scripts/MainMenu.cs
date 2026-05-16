using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class MainMenu : MonoBehaviour
{
    public Texture2D customCursor;
    public Text difficultyText;
    private string[] modes = { "Легко", "Нормально", "Хардкор" };
    private int currentIndex = 1; 

    void Start()
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayMusic(AudioManager.instance.menuMusic);
        }
        Cursor.SetCursor(customCursor, Vector2.zero, CursorMode.ForceSoftware);
        currentIndex = PlayerPrefs.GetInt("Difficulty", 1);
        UpdateDisplay();
    }

    public void NextDifficulty()
    {
        currentIndex = (currentIndex + 1) % modes.Length;
        SaveAndUpdate();
    }

    public void PreviousDifficulty()
    {
        currentIndex--;
        if (currentIndex < 0) currentIndex = modes.Length - 1;
        SaveAndUpdate();
    }

    void SaveAndUpdate()
    {
        if (AudioManager.instance != null)
            AudioManager.instance.PlaySFX(AudioManager.instance.clickSound);
        PlayerPrefs.SetInt("Difficulty", currentIndex);
        PlayerPrefs.Save();
        UpdateDisplay();
    }

    void UpdateDisplay()
    {
        if (difficultyText == null) return;
        difficultyText.text = modes[currentIndex];

        if (currentIndex == 0) difficultyText.color = Color.green;
        if (currentIndex == 1) difficultyText.color = Color.white;
        if (currentIndex == 2) difficultyText.color = Color.red;
    }

    public void PlayGame()
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlaySFX(AudioManager.instance.clickSound);
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void QuitGame()
    {
        Debug.Log("Вихід из гри...");
        Application.Quit();
    }
}
