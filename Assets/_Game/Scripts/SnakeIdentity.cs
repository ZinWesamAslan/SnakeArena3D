using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnakeIdentity : MonoBehaviour
{
    [SerializeField] private int playerId = 1;
    [SerializeField] private string playerName = "P1";

    public int PlayerId
    {
        get { return playerId; }
    }

    public string PlayerName
    {
        get { return playerName; }
    }

    public void SetPlayerInfo(int id, string name)
    {
        playerId = id;
        playerName = name;
    }
}
