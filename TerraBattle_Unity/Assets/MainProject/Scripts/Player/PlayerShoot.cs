using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;
using Unity.Burst.CompilerServices;
using UnityEngine.UIElements;
using System;


/*
 * <summary>
 * This class handles all shooting logic with rendering
 * </summary>
 */
public class PlayerShoot : NetworkBehaviour
{
    private const KeyCode shootKey = KeyCode.Mouse0;
    private bool canShoot = true;
    [SerializeField] int damage = 10;
    [SerializeField] float fireRate = 0.15f;
    [SerializeField] Transform shootOrigin;
    [SerializeField] Camera playerCam;
    [SerializeField] float shootRange = 100f;
    [SerializeField] float lineDuration = 0.03f;

    private float lastFireTime;

    [SerializeField] private ParticleSystem muzzleFlash, hitPlayerEffect, hitEnvEffect;

    LineRenderer shootLine;
    WaitForSeconds shootWait;
    WaitForSeconds lineDisplayTime;

    private LayerMask selfPlayerLayer = 7;
    public LayerMask weaponHitLayers;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        // Initialization of wait times and layer assignment
        shootWait = new WaitForSeconds(fireRate);
        lineDisplayTime = new WaitForSeconds(lineDuration);

        if (IsOwner)
        {
            gameObject.layer = selfPlayerLayer;
            foreach (Transform child in transform)
            {
                child.gameObject.layer = selfPlayerLayer; 
            }
        }
    }

    private void Awake()
    {
        shootLine = GetComponentInChildren<LineRenderer>();
    }

     /*
      * <summary>
      * Update method for checking shooting input and game state.
      * </summary>
      */
    void Update()
    {
        if (!IsOwner) return;
        if (GameManager.Instance.gameStarted == false) return;
        if (PlayerManager.GetPlayerDead(OwnerClientId) == true) return;

        if (Input.GetKeyDown(shootKey) && canShoot)
        {
            Vector3 rayOrigin = playerCam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 0));
            Shoot_ServerRpc(shootOrigin.position, rayOrigin, playerCam.transform.forward, shootRange);
        }
    }

    /*
     * <summary>
     * Server RPC for handling shooting logic and validation.
     * </summary>
     */
    [ServerRpc(RequireOwnership = false)]
    void Shoot_ServerRpc(Vector3 shootOriginPos, Vector3 rayOrigin, Vector3 rayDirection, float range, ServerRpcParams serverRpcParams = default)
    {
        var clientId = serverRpcParams.Receive.SenderClientId;
        if (NetworkManager.ConnectedClients.ContainsKey(clientId))
        {   
            if (canShoot)
            {
                Debug.Log("Client " + OwnerClientId + " wants to shoot");
                Shoot_ClientRpc(shootOriginPos, rayOrigin, rayDirection, range);
            }
        }
    }

    /*
     * <summary>
     * Client RPC for handling shooting visualization and effects.
     * </summary>
     */
    [ClientRpc]
    void Shoot_ClientRpc(Vector3 shootOriginPos, Vector3 rayOrigin, Vector3 rayDirection, float range)
    {
        Debug.Log("Client " + OwnerClientId + " shooting");

        AnimateWeapon_ServerRpc();
        shootLine.SetPosition(0, shootOriginPos);

        if (Physics.Raycast(rayOrigin, rayDirection, out RaycastHit hit, range))
        {
            shootLine.SetPosition(1, hit.point);
            if (hit.transform.TryGetComponent(out PlayerHealth health))
            {
                Debug.Log("client " + OwnerClientId + "is calling this");
                Instantiate(hitPlayerEffect, hit.point, Quaternion.Euler(hit.normal));
                health.PlayerTakeDamage_ServerRpc(damage, OwnerClientId);         
            }
            else
            {
                Instantiate(hitEnvEffect, hit.point, Quaternion.Euler(hit.normal));
            }
        }
        else
        {
            shootLine.SetPosition(1, rayOrigin + (rayDirection * range));
        }
        StartCoroutine(CanShootUpdater());
        StartCoroutine(DisableLineRenderer());
    }

     /*
      * <summary>
      * Coroutine for managing shooting cooldown.
      * </summary>
      */
    IEnumerator CanShootUpdater()
    {
        canShoot = false;
        yield return shootWait;
        canShoot = true;
    }


    /*
     * <summary>
     * Coroutine for managing LineRenderer display time.
     * </summary>
     */
    IEnumerator DisableLineRenderer()
    {
        shootLine.enabled = true;
        yield return lineDisplayTime;
        shootLine.enabled = false;
    }

  /*
   * <summary>
   * Server RPC for animating the weapon muzzle flash.
   * </summary>
   */
    [ServerRpc(RequireOwnership = false)]
    public void AnimateWeapon_ServerRpc()
    {
        PlayMuzzleFlash_ClientRpc();
    }

    /*
     * <summary>
     * Client RPC for playing the muzzle flash particle effect.
     * </summary>
     */
    [ClientRpc]
    private void PlayMuzzleFlash_ClientRpc()
    {
        muzzleFlash.Play();
    }
}
