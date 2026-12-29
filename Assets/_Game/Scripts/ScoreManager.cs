using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public int scoreP1;
    public int scoreP2;

    [SerializeField] private int winningScore = 500;
    [SerializeField] private TextMeshProUGUI scoreTextP1;
    [SerializeField] private TextMeshProUGUI scoreTextP2;

    [SerializeField] private TextMeshProUGUI nameTextP1;
    [SerializeField] private TextMeshProUGUI nameTextP2;

    [SerializeField] private AudioSource collectSound;
    [SerializeField] private AudioSource winSound;
    [SerializeField] private CollectibleSpawner spawner;

    private string nameP1 = "Player 1";
    private string nameP2 = "Player 2";

    private void Start()
    {
        RefreshUI();
    }

    public void SetPlayerNames(string p1Name, string p2Name)
    {
        nameP1 = string.IsNullOrEmpty(p1Name) ? "P1" : p1Name;
        nameP2 = string.IsNullOrEmpty(p2Name) ? "P2" : p2Name;
        RefreshUI();
    }

    public void AddScore(int playerId, int amount)
    {
        if (playerId == 2)
        {
            scoreP2 += amount;
        }
        else
        {
            scoreP1 += amount;
        }

        RefreshUI();

        if (collectSound != null)
        {
            collectSound.Play();
        }

        if (spawner != null)
        {
            spawner.Spawn();
        }

        if (scoreP1 >= winningScore || scoreP2 >= winningScore)
        {
            if (winSound != null)
            {
                winSound.Play();
            }

            int winner = scoreP1 >= winningScore ? 1 : 2;
            Debug.Log("Player " + winner + " reached winning score!");
        }
    }

    private void RefreshUI()
    {
        if (nameTextP1 != null)
        {
            nameTextP1.text = nameP1;
        }

        if (nameTextP2 != null)
        {
            nameTextP2.text = nameP2;
        }

        if (scoreTextP1 != null)
        {
            scoreTextP1.text = " " + scoreP1;
        }

        if (scoreTextP2 != null)
        {
            scoreTextP2.text = " " + scoreP2;
        }
    }
}
