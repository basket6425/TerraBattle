using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;


/*
 * <summary>
 * This class handles Player spawn logic and Game end logic
 * </summary>
 */
public class GameManager : NetworkBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private Transform playerPrefab;

    // Variable destined to be used to define the winner / useless for now
    public NetworkVariable<ulong> winnderId = new NetworkVariable<ulong>();

    public bool gameStarted;
    public event EventHandler OnGameOver;

    public int numberOfClients;
    public int numberOfDeaths;


    private void Awake()
    {
        Instance = this;
        gameStarted = false;
    }

    /*
     * <summary>
     * Overrides the OnNetworkSpawn method to handle initialization logic when the object is spawned in the network.
     * 
     * If running on the server, subscribe to the SceneManager's OnLoadEventCompleted event  
     * </summary>     
     */
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (!IsServer)
        {
            enabled = false;
        }

        if (IsServer)
        {
            NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += SceneManager_OnLoadEventCompleted;
        }
    }

     /*
      * <summary>
      * Event handler triggered when a scene finishes loading. Spawns player objects for each connected client.
      * </summary>
      *
      * <param name="sceneName">The name of the loaded scene.</param>
      * <param name="loadSceneMode">The mode in which the scene was loaded.</param>
      * <param name="clientsCompleted">List of client IDs that completed loading the scene.</param>
      * <param name="clientsTimedOut">List of client IDs that timed out during scene loading.</param>
      */
    private void SceneManager_OnLoadEventCompleted(string sceneName, UnityEngine.SceneManagement.LoadSceneMode loadSceneMode, List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        foreach (ulong clientId in NetworkManager.Singleton.ConnectedClientsIds)
        {
            Transform playerTransform = Instantiate(playerPrefab);
            playerTransform.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId, true);
        }
    }


    /*
     * <summary>
     * Checks the current game state by counting the number of player deaths. If all players, except one, have died,
     * determines the winner and triggers the display of the game over UI for all clients.
     * </summary>
     */
    public void CheckGameState()
    {
        numberOfDeaths = 0;
        foreach (ulong clientId in NetworkManager.Singleton.ConnectedClientsIds)
        {
            if (PlayerManager.GetPlayerDead(clientId))
            {
                numberOfDeaths++;
            }

            numberOfClients = NetworkManager.Singleton.ConnectedClients.Count;
            int threshold = numberOfClients - 1;
            if (numberOfDeaths >= threshold)
            {
                //GetWinner(); -Failed implementation
                ShowGameOverUI_ClientRpc();
            }
        }
    }

    /*
     * <summary>
     * Triggers Game Over UI for all clients
     * </summary>
     */
    [ClientRpc]
    private void ShowGameOverUI_ClientRpc()
    {
        OnGameOver?.Invoke(this, EventArgs.Empty);
    }


    // Failed implementation - nothing to see
    private void GetWinner()
    {
        foreach (ulong clientId in NetworkManager.Singleton.ConnectedClientsIds)
        {
            if (PlayerManager.GetPlayerDead(clientId) == false)
            {
                winnderId.Value = clientId;
                return;
            }
            else
            {
                continue;
            }
        }
    }
}