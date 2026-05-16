using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public Transform[] allPoints;
    public GameObject[] allPrefabs;

    [Header("Настройки интерфейса")]
    public Text timerText;
    public Text targetListText;
    public Image timerFill; 

    [Header("Параметры уровня")]
    public int currentLevel = 1;
    private int itemsToFindCount;
    private int totalItemsToSpawn;
    public float timeLeft;
    private float maxTime;

    [Header("Интерфейс уровня")]
    public Text levelText;

    [Header("Панели состояния")]
    public GameObject gameOverPanel;
    [Header("Анимация перехода")]
    public Animator transitionAnimator; 
    public Text transitionLevelText;

    private List<GameObject> spawnedItems = new List<GameObject>();
    private List<string> targetNames = new List<string>();
    private int foundCount = 0;
    private bool isGameActive = false;

    public void StartGame()
    {
        StartCoroutine(LevelTransitionRoutine());
    }

    IEnumerator LevelTransitionRoutine()
    {
        int difficulty = PlayerPrefs.GetInt("Difficulty", 1);
        float multiplier = 1f;
        float baseTime = 60f;

        if (difficulty == 0) multiplier = 1f;      
        else if (difficulty == 1) multiplier = 2f; 
        else if (difficulty == 2)
        {
            multiplier = 4f;
            baseTime = 55f;
        }

        float initialTime = Mathf.Max(15f, baseTime - ((currentLevel-1) * multiplier));
       

        isGameActive = false;

        if (transitionLevelText != null)
            transitionLevelText.text = "Рівень " + currentLevel;

        if (timerText != null) timerText.text = Mathf.CeilToInt(initialTime).ToString();
        if (timerFill != null) timerFill.fillAmount = 1f;

        if (targetListText != null) targetListText.text = "Завантаження...";

        if (transitionAnimator != null)
            transitionAnimator.Play("Level", -1, 0f);


        yield return new WaitForSeconds(0.5f);

        
        if (AudioManager.instance != null)
            AudioManager.instance.PlayMusic(AudioManager.instance.gameMusic);

        itemsToFindCount = currentLevel + 2;
        totalItemsToSpawn = itemsToFindCount + (currentLevel * 3);
        timeLeft = initialTime;
        maxTime = timeLeft;
        
        if (levelText != null) levelText.text = "Рівень " + currentLevel;

        ClearLevel();
        SpawnEverything();
        SelectTargets();

        yield return new WaitForSeconds(0.5f);

        isGameActive = true;
        foundCount = 0;
    }

    public void RestartGame()
    {
        
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

       
        if (AudioManager.instance != null)
            AudioManager.instance.PlaySFX(AudioManager.instance.clickSound);

        currentLevel = 1;
        StartGame();
    }

    void SpawnEverything()
    {
        List<Transform> points = allPoints.OrderBy(x => Random.value).ToList();
        List<GameObject> prefabs = allPrefabs.OrderBy(x => Random.value).ToList();

        int spawnCount = Mathf.Min(new int[] { points.Count, prefabs.Count, totalItemsToSpawn });

        for (int i = 0; i < spawnCount; i++)
        {
            GameObject item = Instantiate(prefabs[i], points[i].position, Quaternion.identity);
            item.transform.SetParent(points[i]);
            spawnedItems.Add(item);
            item.GetComponent<HiddenItem>().manager = this;
        }
    }

    void SelectTargets()
    {
        targetNames.Clear();
       
        var targets = spawnedItems.OrderBy(x => Random.value).Take(itemsToFindCount).ToList();

        foreach (var t in targets)
        {
            targetNames.Add(t.GetComponent<HiddenItem>().itemName);
        }
        UpdateUIList();
    }

    void UpdateUIList()
    {
        targetListText.text = "Потрібно знайти:\n" + string.Join("\n", targetNames);
    }

    public void ItemFound(string name, GameObject itemObj)
    {
        if (!isGameActive) return;

        if (targetNames.Contains(name))
        {
            targetNames.Remove(name);
            foundCount++;
            itemObj.SetActive(false);
            AudioManager.instance.PlaySFX(AudioManager.instance.correctSound);
            UpdateUIList();
        } else {
            AudioManager.instance.PlaySFX(AudioManager.instance.wrongSound);
        }
        if (foundCount >= itemsToFindCount) GameOver(true);
    }

    void Update()
    {
        if (isGameActive && timeLeft > 0)
        {
            Debug.Log("Время идет: " + timeLeft); 
            timeLeft -= Time.deltaTime;
        
            if (timerFill != null) timerFill.fillAmount = timeLeft / maxTime;
            timerText.text = Mathf.CeilToInt(timeLeft).ToString();

            if (timeLeft <= 0) GameOver(false);
        }
    }

    void GameOver(bool win)
    {
        isGameActive = false;

        if (win)
        {
            if (AudioManager.instance != null) AudioManager.instance.PlaySFX(AudioManager.instance.winSound);
            targetListText.text = "Перемога!\nРівень " + currentLevel + " пройдено!";
            currentLevel++;

            Invoke("StartGame", 3f);
        }
        else
        {
            if (AudioManager.instance != null) AudioManager.instance.PlaySFX(AudioManager.instance.lossSound);

            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }

            targetListText.text = "Час вийшов!";
        }
    }

    public void GoToMenu()
    {
        if (AudioManager.instance != null)
            AudioManager.instance.PlaySFX(AudioManager.instance.clickSound);

        SceneManager.LoadScene(0);
    }

    void ClearLevel()
    {
        foreach (var item in spawnedItems) { if (item != null) Destroy(item); }
        spawnedItems.Clear();
    }
}