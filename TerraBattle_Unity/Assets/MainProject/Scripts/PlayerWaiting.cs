using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerWaiting : MonoBehaviour
{
    [SerializeField] private int playerIndex;
    [SerializeField] private GameObject playerReadySphere;
    [SerializeField] private TextMeshPro playerNameText;

    private PlayerData playerData;

    private void Start()
    {
        GameMultiplayer.Instance.OnPlayerDataNetworkListChanged += Instance_OnPlayerDataNetworkListChanged;
        PlayerReady.Instance.OnReadyChanged += PlayerReady_OnReadyChanged;

        UpdatePlayer();
    }

    private void PlayerReady_OnReadyChanged(object sender, System.EventArgs e)
    {
        UpdatePlayer();
    }

    private void Instance_OnPlayerDataNetworkListChanged(object sender, System.EventArgs e)
    {
        UpdatePlayer();
    }


    /*
     * Updates the player UI based on the current player's state.
     */
    private void UpdatePlayer()
    {
        if (GameMultiplayer.Instance.IsPlayerIndexConnected(playerIndex))
        {
            UpdateReadySphere();
            Show();

            playerData = GameMultiplayer.Instance.GetPlayerDataFromPlayerIndex(playerIndex);
            playerNameText.text = playerData.playerName.ToString();
        }
        else
        {  
            //UpdateReadySphere();
            Hide();
        }
    }

    /*
     * Updates the visual representation of the player's ready state.
     * Retrieve player data and update the color of the ready sphere.
     */
    private void UpdateReadySphere()
    {
        PlayerData playerData = GameMultiplayer.Instance.GetPlayerDataFromPlayerIndex(playerIndex);
        if (PlayerReady.Instance.IsPlayerReady(playerData.clientId))
        {
            playerReadySphere.GetComponent<MeshRenderer>().material.color = Color.green;
        }
        else
        {
            playerReadySphere.GetComponent<MeshRenderer>().material.color = Color.red;
        }     
    }

    private void Show()
    {
        gameObject.SetActive(true);
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        GameMultiplayer.Instance.OnPlayerDataNetworkListChanged -= Instance_OnPlayerDataNetworkListChanged;
    }
}
