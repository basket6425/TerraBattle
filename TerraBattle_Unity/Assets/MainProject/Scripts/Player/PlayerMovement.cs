using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;


/*
 * <summary>
 * This class handles all player movement and it handles 
 * the fall at game start.
 * </summary>
 */
public class PlayerMovement : NetworkBehaviour
{
    private Transform playerTransform;

    // Movement variables
    private float moveSpeed = 4.0f;
    private float sprintSpeed = 10f;
    private float rotationSpeed;
    private float currentMoveSpeed;

    private KeyCode sprintKey = KeyCode.LeftShift;

    float yRotation;

    private Rigidbody rb;

    // Rotation variables
    [SerializeField] private PlayerCamera Sensitivity;


    /*
     * <summary>
     * Initializes a new player in the PlayerManager using the owner's client ID.
     * </summary>
     * <param name="OwnerClientId">The client ID of the player to be initialized.</param>
     */
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        PlayerManager.InitializeNewPlayer(OwnerClientId);
        if (!IsOwner)
        { 
            enabled = false;
            return; 
        }     
    }

    void Start()
    {
        playerTransform = transform;
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
    }

    void Update()
    {
        if (!IsOwner) return;
        if (PlayerManager.GetPlayerDead(OwnerClientId) == true) return;
        HandleGravity();
        HandleMovement();
        HandleRotation();
    }

    private void HandleMovement()
    {
        // Get movement direction input
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        Vector3 moveDirection = new Vector3(horizontalInput, 0.0f, verticalInput);
        moveDirection.Normalize(); // Normalize in order to avoid a higher speed in diagonal
        Vector3 moveVelocity = moveDirection * currentMoveSpeed;
        playerTransform.Translate(moveVelocity * Time.deltaTime);

        // Walking & Sprinting logic
        currentMoveSpeed = moveSpeed;
        if (Input.GetKey(sprintKey)) currentMoveSpeed = sprintSpeed;
    }

    private void HandleRotation()
    {
        // Get mouse input
        rotationSpeed = Sensitivity.GetMouseSensitvity();
        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * rotationSpeed;
        //float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * Sensitivity.GetMouseSensitvity();

        yRotation += mouseX;
        playerTransform.rotation = Quaternion.Euler(0, yRotation, 0);
    }

    private void HandleGravity()
    {
        Vector3 newPosition = new Vector3(transform.position.x, 0, transform.position.z);

        if (playerTransform.position.y > 0)
        {
            rb.useGravity = true;
        }
        else if (playerTransform.position.y <= 0)
        {
            rb.useGravity = false;
            playerTransform.position = newPosition;
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        else
        {
            rb.useGravity = false;
            playerTransform.position = newPosition;
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}
