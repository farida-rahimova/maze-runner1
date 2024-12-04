using UnityEngine;

public class DoorController : MonoBehaviour
{
    public float openSpeed = 2f; // Speed of door opening
    public float openAngle = -10f; // How far the door opens (negative for opposite direction)
    private bool isOpen = false; // Track whether the door is open
    private bool isOpening = false; // Track if door is currently opening

    private Quaternion closedRotation; // Initial door rotation
    private Quaternion openRotation; // Target door rotation

    void Start()
    {
        // Save the initial and open rotation
        closedRotation = transform.rotation;
        openRotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.y + openAngle, transform.eulerAngles.z);
    }

    void Update()
    {
        // Smoothly rotate the door to its target position if opening
        if (isOpening)
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, openRotation, Time.deltaTime * openSpeed);

            // Stop opening when close to the target rotation
            if (Quaternion.Angle(transform.rotation, openRotation) < 1f)
            {
                transform.rotation = openRotation; // Snap to target rotation
                isOpening = false;
            }
        }
    }

    public void OpenDoor()
    {
        if (!isOpen)
        {
            isOpen = true; // Mark as open
            isOpening = true; // Start opening
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // Make sure the player has the "Player" tag
        {
            OpenDoor();
        }
    }
}
