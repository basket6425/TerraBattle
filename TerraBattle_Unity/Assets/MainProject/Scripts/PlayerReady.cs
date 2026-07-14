using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;


/*
 * <summary>
 * PlayerReady class manages player readiness status in the lobby.
 * </summary>
 */
public class PlayerReady : NetworkBehaviour
{
    public static PlayerReady Instance { get; private set; }

    public event EventHandler OnReadyChanged;
    private Dictionary<ulong, bool> playerReadyDictionary;

    private void Awake()
    {
        Instance = this;
        playerReadyDictionary = new Dictionary<ulong, bool>();
    }

    public void SetPlayerReady()
    {
        SetPlayerReady_ServerRpc();
    }

    /*
     * <summary>
     * ServerRpc to set a player as ready, called on the server.
     * Dictionary used to get Player readiness.
     * </summary>
     */
    [ServerRpc(RequireOwnership = false)]
    private void SetPlayerReady_ServerRpc(ServerRpcParams serverRpcParams = default)
    {
        playerReadyDictionary[serverRpcParams.Receive.SenderClientId] = true;
        SetPlayerReady_ClientRpc(serverRpcParams.Receive.SenderClientId);

        bool allClientsReady = true;
        foreach (ulong clientId in NetworkManager.Singleton.ConnectedClientsIds)
        {
            if (!playerReadyDictionary.ContainsKey(clientId) || !playerReadyDictionary[clientId])
            {
                allClientsReady = false;
                break;
            }
        }

        if (allClientsReady)
        {
            GameLobby.Instance.DeleteLobby();
            Loader.LoadNetwork(Loader.Scene.GameScene);
        }
    }

    /*
     * <summary>
     * ClientRpc to inform clients about a player's readiness change.
     * </summary>
     */
    [ClientRpc]
    private void SetPlayerReady_ClientRpc(ulong clientId)
    {
        playerReadyDictionary[clientId] = true;

        OnReadyChanged?.Invoke(this, EventArgs.Empty);
    }

    public bool IsPlayerReady(ulong clientId)
    { 
        return playerReadyDictionary.ContainsKey(clientId) && playerReadyDictionary[clientId];
    
    
    
    
    }

}
