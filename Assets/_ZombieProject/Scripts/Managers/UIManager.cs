using System;
using System.Collections.Generic;
using _ZombieProject.Scripts.Base;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _ZombieProject.Scripts.Managers
{
    public class UIManager : Singleton<UIManager>
    {
        [SerializeField]
        private GameObject mainMenuScreen;
        [SerializeField]
        private GameObject gamePlayScreen;
        [SerializeField]
        private GameObject gameOverScreen;
        [SerializeField]
        private TMP_Text scoreDisplay;
        [SerializeField]
        private TMP_Text totalScoreDisplay;
        [SerializeField]
        private int totalScore;
        [SerializeField]
        private List<GameObject> allUIScreens = new List<GameObject>();

        private void OnEnable()
        {
            ShowMainMenu();
            EventManager.AddScoreToPlayer += AddScoreToPlayer;
            EventManager.GameEnded += OnGameOver;
        }

        private void OnDisable()
        {
            EventManager.AddScoreToPlayer -= AddScoreToPlayer;
            EventManager.GameEnded -= OnGameOver;
        }

        private void ShowMainMenu()
        {
            DisableAllScreens();
            mainMenuScreen.SetActive(true);
        }

        private void ShowGamePlayScreen()
        {
            DisableAllScreens();
            gamePlayScreen.SetActive(true);
        }
        
        private void ShowGameOverScreen()
        {
            DisableAllScreens();
            gameOverScreen.SetActive(true);
            
            if(totalScoreDisplay != null)
                totalScoreDisplay.text = totalScore.ToString();
        }

        private void DisableAllScreens()
        {
            for (int i = 0; i < allUIScreens.Count; i++)
            {
                allUIScreens[i].SetActive(false);
            }
        }

        public void StartGameClicked()
        {
            ShowGameOverScreen();
            EventManager.GameStarted?.Invoke();
        }
        
        private void OnGameOver()
        {
            ShowGameOverScreen();
        }

        private void OnRestartGameClicked()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        private void AddScoreToPlayer(int scoreToAdd)
        {
            totalScore += scoreToAdd;
            scoreDisplay.text = totalScore.ToString();
        }
        
    }
}