using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class StoryController : MonoBehaviour
{
    [Header("Настройки текста")]
    public Text textDisplay;
    public GameObject nextButton;
    public string[] sentences;
    public float typingSpeed = 0.05f;

    [Header("Шрифты")]
    public Font standardFont; 
    public Font letterFont;

    [Header("Связь с игрой")]
    public GameObject gameRooms;
    public GameObject gameplayUI;
    public LevelManager levelManager;

    private int index;
    private Coroutine typingCoroutine; 
    private bool isTyping = false;


    void Start()
    {
        if (AudioManager.instance != null)
            AudioManager.instance.PlayMusic(AudioManager.instance.storyMusic);
        gameRooms.SetActive(false);
        gameplayUI.SetActive(false);
        gameObject.SetActive(true);

        typingCoroutine = StartCoroutine(Type());
    }

    void Update()
    {
        if (textDisplay.text == sentences[index])
        {
            nextButton.SetActive(true);
        }
    }

    IEnumerator Type()
    {
        isTyping = true; 
        nextButton.SetActive(false);
        textDisplay.text = "";
        if (index == 3)
        {
            textDisplay.font = letterFont;
            textDisplay.fontStyle = FontStyle.Italic; 
        }
        else
        {
            textDisplay.font = standardFont;
            textDisplay.fontStyle = FontStyle.Normal;
        }
        foreach (char letter in sentences[index].ToCharArray())
        {
            textDisplay.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false; 
    }

    public void OnScreenClick()
    {
        if (isTyping)
        {
            StopCoroutine(typingCoroutine);
            textDisplay.text = sentences[index];
            isTyping = false;
            nextButton.SetActive(true);
        }
    }

    public void NextSentence()
    {
        if (AudioManager.instance != null)
            AudioManager.instance.PlaySFX(AudioManager.instance.clickSound);

        if (index < sentences.Length - 1)
        {
            index++;
            textDisplay.text = "";
            typingCoroutine = StartCoroutine(Type());
        }
        else
        {
            EndStory();
        }
    }

    void EndStory()
    {
        gameObject.SetActive(false); 
        gameRooms.SetActive(true);   
        gameplayUI.SetActive(true);  

        if (levelManager != null)
        {
            levelManager.StartGame();
        }
    }
}