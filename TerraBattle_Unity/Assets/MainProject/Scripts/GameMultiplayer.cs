using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameMultiplayer : NetworkBehaviour
{
    public const int MAX_PLAYER_AMOUNT = 4;
    private const string PLAYER_PREFS_NAME = "Player";
    
    public static GameMultiplayer Instance { get; private set; }

    public event EventHandler OnTryingToJoinGame;
    public event EventHandler OnFailedToJoinGame;
    public event EventHandler OnPlayerDataNetworkListChanged;

    private NetworkList<PlayerData> playerDataNetworkList;

    private string playerName;

    private PlayerData playerData;

    public NetworkVariable<float> latitude = new NetworkVariable<float>(0f);
    public NetworkVariable<float> longitude = new NetworkVariable<float>(0f);


    private void Awake()
    {
        Instance = this;

        DontDestroyOnLoad(gameObject);

        playerDataNetworkList = new NetworkList<PlayerData>();
        playerDataNetworkList.OnListChanged += PlayerDataNetworkList_OnListChanged;

        playerName = PlayerPrefs.GetString(PLAYER_PREFS_NAME, "Player" + UnityEngine.Random.Range(1, 1000));
    }

    public string GetPlayerName()
    {
        if (playerName == "")
        {
            return PlayerPrefs.GetString(PLAYER_PREFS_NAME, "Player" + UnityEngine.Random.Range(1, 1000));
        }
        else
        {
            return playerName;
        }      
    }

    public void SetPlayerName(string newPlayerName)
    {
        this.playerName = newPlayerName;
        PlayerPrefs.SetString(PLAYER_PREFS_NAME, newPlayerName);
    }

    /*
     * Set the player's name on the server.
     */
    [ServerRpc(RequireOwnership = false)]
    public void SetPlayerName_ServerRpc(string newPlayerName, ServerRpcParams serverRpcParams = default)
    {
        int playerDataIndex = GetPlayerDataIndexFromClientId(serverRpcParams.Receive.SenderClientId);

        playerData = playerDataNetworkList[playerDataIndex];
        playerData.playerName = newPlayerName;

        playerDataNetworkList[playerDataIndex] = playerData;
    }

    /*
     * Event handler for changes in player data list.
     */
    private void PlayerDataNetworkList_OnListChanged(NetworkListEvent<PlayerData> changeEvent)
    {
        OnPlayerDataNetworkListChanged?.Invoke(this, EventArgs.Empty);
    }

    /*
     * Start hosting a multiplayer game.
     */
    public void StartHost()
    {
        NetworkManager.Singleton.ConnectionApprovalCallback += NetworkManager_ConnectionApprovalCallback;
        NetworkManager.Singleton.OnClientConnectedCallback += NetworkManager_OnClientConnectedCallback;
        NetworkManager.Singleton.OnClientDisconnectCallback += NetworkManager_Server_OnClientDisconnectCallback;
        NetworkManager.Singleton.StartHost();
    }

    /*
     * Event handler for client disconnection on the host.
     */
    private void NetworkManager_Server_OnClientDisconnectCallback(ulong clientId)
    {
        for (int i = 0; i < playerDataNetworkList.Count; i++)
        {
            PlayerData playerData = playerDataNetworkList[i];
            if (playerData.clientId == clientId)
            {
                playerDataNetworkList.RemoveAt(i);
            }
        }
    }

     /*
      * Event handler for client connection on the host.
      */
    private void NetworkManager_OnClientConnectedCallback(ulong clientId)
    {
        playerDataNetworkList.Add(new PlayerData { clientId = clientId });

        SetPlayerName_ServerRpc(GetPlayerName());
    }

     /*
      * Start a client to join a multiplayer game.
      */
    public void StartClient()
    {
        OnTryingToJoinGame?.Invoke(this, EventArgs.Empty);

        NetworkManager.Singleton.OnClientDisconnectCallback += NetworkManager_Client_OnClientDisconnectCallback;
        NetworkManager.Singleton.OnClientConnectedCallback += NetworkManager_Client_OnClientConnectedCallback;
        NetworkManager.Singleton.StartClient();
    }

    /*
     * Event handler for client connection on a client.
     */
    private void NetworkManager_Client_OnClientConnectedCallback(ulong clientId)
    {
        SetPlayerName_ServerRpc(GetPlayerName());
    }


  /*
   * Connection approval callback for the network manager.
   */
    private void NetworkManager_ConnectionApprovalCallback(NetworkManager.ConnectionApprovalRequest connectionApprovalRequest, NetworkManager.ConnectionApprovalResponse connectionApprovalResponse)
    {
        if (SceneManager.GetActiveScene().name != Loader.Scene.WaitingRoomScene.ToString())
        {
            connectionApprovalResponse.Approved = false;
            connectionApprovalResponse.Reason = "Game has already started";
            return;
        }

        if (NetworkManager.Singleton.ConnectedClientsIds.Count >= MAX_PLAYER_AMOUNT)
        {
            connectionApprovalResponse.Approved = false;
            connectionApprovalResponse.Reason = "Game is full";
            return;
        }

        connectionApprovalResponse.Approved = true;
    }

    /*
     * Event handler for client disconnection on a client.
     */
    private void NetworkManager_Client_OnClientDisconnectCallback(ulong clientId)
    {
        OnFailedToJoinGame?.Invoke(this, EventArgs.Empty);
    
    }

    /*
     * Check if a player with the given index is connected.
     */
    public bool IsPlayerIndexConnected(int playerIndex)
    { 
        return playerIndex < playerDataNetworkList.Count;
    }


    /*
     * Get player data from a given player index.
     */
    public PlayerData GetPlayerDataFromPlayerIndex(int playerIndex)
    {
        return playerDataNetworkList[playerIndex];
    }

    /*
     * Get player data index from a given client ID.
     */
    public int GetPlayerDataIndexFromClientId(ulong clientId)
    {
        for (int i = 0; i < playerDataNetworkList.Count; i++)
        {
            if (playerDataNetworkList[i].clientId == clientId)
            {
                return i;
            }
        }
        return -1;
    }

    public void SetMapCoordinates()
    {
        if (IsHost)
        {
            latitude.Value = PlayerPrefs.GetFloat("Latitude");
            longitude.Value = PlayerPrefs.GetFloat("Longitude");
        }
        else return;
    }
}
