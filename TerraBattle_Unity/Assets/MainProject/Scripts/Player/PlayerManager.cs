using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;
using Unity.Networking.Transport;
using System;
using Unity.Services.Lobbies.Models;


/*
 * <summary>
 * Manages player-related logic and data synchronization in the network.
 * </summary>
 */
public class PlayerManager : NetworkBehaviour
{
    public static PlayerManager Instance;

    public Dictionary<ulong, Player> players = new Dictionary<ulong, Player>();

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
    }

    private void Awake()
    {
        Instance = this;
    }

  /*
   * <summary>
   * Initializes a new player in the dictionary.
   * </summary>
   */
    public static void InitializeNewPlayer(ulong clientId)
    {
        Instance.players.Add(clientId, new Player());
    }


 /*
  * <summary>
  * Manages player death, updates scores, and checks game state.
  * </summary>
  */
    public static void PlayerDeathManager(ulong player, ulong killer)
    {
        if (Instance.players.TryGetValue(killer, out Player playerKiller))
            playerKiller.score++;

        if (Instance.players.TryGetValue(player, out Player playerDead))
            playerDead.isPlayerDead = true;
            playerDead.deaths++;

        GameManager.Instance.CheckGameState();
    }

    public static bool GetPlayerDead(ulong clientId)
    {
        return Instance.players[clientId].isPlayerDead;
    }

    public static bool SetPlayerDead(ulong clientId)
    {
        return Instance.players[clientId].isPlayerDead = true;
    }

    public static int GetPlayerScore(ulong clientId)
    {
        return Instance.players[clientId].score;
    }

  /*
   * <summary>
   * Data structure to hold player information.
   * </summary>
   */
    public class Player
    {
        public int score = 0;
        public int deaths = 0;
        public bool isPlayerDead = false;
    }
}
