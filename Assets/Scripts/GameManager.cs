using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{

    public static GameManager Instance { get; private set; }
    [SerializeField]
    private Slider timerBar;

    [SerializeField]
    public float gameLength = 30.0f;

    [SerializeField]
    private GameObject gameOverPanel;

    [SerializeField]
    private Text pointsText;

    public static event Action<int> OnScoreChanged;

    public int points;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timerBar.maxValue = gameLength;
        timerBar.value = gameLength;

        gameOverPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            EnhancedVisionManager.Instance.ToggleEnhancedVision(
                !EnhancedVisionManager.Instance.EnhancedVisionOn);
        }

        //decrement timer
        gameLength -= Time.deltaTime;

        timerBar.value = gameLength;
        
        //end game
        if (gameLength <= 0.0f)
        {
            GameOver();
           
        }
    }

    private void GameOver()
    {
        gameOverPanel.SetActive(true);
    }

    public void Replay()
    {
        SceneManager.LoadScene(0); // Reload the scene
    }

    public void Quit()
    {
        Debug.Log("donezo");
        Application.Quit();
    }

    public void AddPoints(int amount)
    {
        points += amount;
        if (pointsText != null)
            pointsText.text = $"Points: {points}";

        //OnScoreChanged?.Invoke(points);
    }
}
