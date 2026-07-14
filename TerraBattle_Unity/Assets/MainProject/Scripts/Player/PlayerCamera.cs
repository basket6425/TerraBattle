using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Netcode;

/*
 * <summary>
 * This class handles Player camera and 
 * rotation to be sync with Player rotation
 * </summary>
 */
public class PlayerCamera : NetworkBehaviour
{
    [SerializeField] private float mouseSensitivity = 400f;
    
    public Transform orientation;

    float xRotation;
    float yRotation;

    public GameObject cameraHolder;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        cameraHolder.SetActive(IsOwner);
    }

    // Disable cursor
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (SceneManager.GetActiveScene().name == "GameScene")
        {
            // get mouse input
            float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * mouseSensitivity;
            float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * mouseSensitivity;

            yRotation += mouseX;
            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -90f, 10f); // limit vertical mouse movement

            // rotate cam and orientation
            transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
            orientation.rotation = Quaternion.Euler(0, yRotation, 0);
        }
    }

    public float GetMouseSensitvity()
    {
        return this.mouseSensitivity;  
    }
}
