using System;
using NUnit.Framework.Internal.Commands;
using TMPro;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TMP_Text attemptsText;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private GameObject ball;
    [SerializeField] private GameObject goalKeeper;
    [SerializeField] private GameObject resultGame;

    private int attempts = 0;
    private const int maxAttempts = 5;
    private bool gameFinish = false;

    [SerializeField] private float resultDeley = 1.5f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateAttemptsText();
        resultGame.SetActive(false);
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void RegisterShot()
    {
        if(gameFinish || attempts >= maxAttempts)return;
        attempts++;
        UpdateAttemptsText();

    }

    private void UpdateAttemptsText()
    {
        attemptsText.text = "Penaltis: " + attempts + " / " + maxAttempts;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void completeShot()
    {
        if(gameFinish) return;
        if (attempts >= maxAttempts)
        {
            gameFinish = true; 
            ball.GetComponent<BallController>().DisableShooting();
            StartCoroutine(ShowFinalResult());
        
            
        }
    }

    private System.Collections.IEnumerator ShowFinalResult()
    {
        yield return new WaitForSeconds(resultDeley);
        
        finalScoreText.text = "GOLES: " + scoreManager.Goals;
        ball.SetActive(false);
        goalKeeper.SetActive(false);
        resultGame.SetActive(true);
        
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
