using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Unity.Netcode;
using Unity.Services.Lobbies.Models;
using UnityEngine;


/*
 * <summary>
 * This class handles Player health and death logic.
 * Synchronizes player deaths between all clients.
 * </summary>
 */
public class PlayerHealth : NetworkBehaviour
{
    [SerializeField] private int maxHealth = 200;
    private int currentHealth;


    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        if (!IsOwner)
        {
            enabled = false;
            return;
        }
    }

    /*
     * <summary>
     * Rpc to allow server to keep track of players health and death status.
     * </summary>
     * <param name="damage"> amount of damage to apply </param>
     * <param name="attackerID"> clientId of the caller of this function </param>
     */
    [ServerRpc(RequireOwnership = false)]
    public void PlayerTakeDamage_ServerRpc(int damage, ulong attackerID)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            PlayerDeath(attackerID);
        }
    }

    /*
     * <summary>
     * When player is dead call for PlayerManager to update both
     * victim and attacker status.   
     * </summary>
     * <param name="attackerID"> clientId of the attacker </param>
     */
    private void PlayerDeath(ulong attackerID)
    {
        PlayerManager.PlayerDeathManager(OwnerClientId, attackerID);
        SetPlayerDead_ServerRpc(OwnerClientId);
    }

    [ServerRpc]
    private void SetPlayerDead_ServerRpc(ulong clientId)
    {
        SetPlayerDead_ClientRpc();
    }

    /*
     * <summary>
     * ClientRpc to inform all clients of this Owner client
     * of deaths status and synchronize disabling collider. 
     * </summary>
     */
    [ClientRpc]
    private void SetPlayerDead_ClientRpc()
    {
        if (TryGetComponent(out Collider collider))
        {
            collider.enabled = false;
        }

        PlayerManager.SetPlayerDead(OwnerClientId);
    }

    //// ---Fail--- \\\\
    //[ServerRpc]
    //public void UpScore_ServerRpc(ulong attackerId)
    //{
    //    UpScore_ClientRpc(attackerId);
    //}


    //[ClientRpc]
    //public void UpScore_ClientRpc(ulong attackerId)
    //{
    //    ScoreUI.setScore(PlayerManager.GetPlayerScore(attackerId));
    //}
}
