using UnityEngine;

public class RotateToFacePlayer : MonoBehaviour
{
    public Transform player; // Reference to the player's transform
    public bool invertDirection = false; // If true, the canvas faces away

    private void Start()
    {
        
    }

    public Transform playerCamera; // Reference to the player's camera

    void LateUpdate()
    {
        if (playerCamera != null)
        {
            // Make the canvas face the player's camera
            transform.LookAt(playerCamera);
            // Flip the canvas to face the camera directly
            transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y + 180, transform.rotation.eulerAngles.z);
        }
    }
}