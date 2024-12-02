using System.Collections.Generic;
using UnityEngine;

public class DungeonGenerator : MonoBehaviour
{
    public GameObject floorPrefab;
    public GameObject wallPrefab;
    public GameObject ceilingPrefab;

    public GameObject floorParent;
    public GameObject wallsParent;

    public GameObject myPlayerObject;

    public bool isRoofNeeded = true;

    private int tilesToRemove = 350;
    int mazeSize = 30;

    bool isPlayerPlaced = false;

    bool[,] mapData;

    // Jumping and gravity variables
    public float jumpHeight = 2f;  // Height of the jump
    public float gravity = -9.81f; // Standard gravity value
    private Vector3 velocity;      // Current velocity of the player
    private bool isGrounded;       // To check if the player is grounded

    // CharacterController for the player movement
    private CharacterController controller;

    void Start()
    {
        mapData = GenerateMazeData();

        controller = myPlayerObject.GetComponent<CharacterController>();

        for (int z = 0; z < mazeSize; z++)
        {
            for (int x = 0; x < mazeSize; x++)
            {
                if (mapData[x, z])
                {
                    CreateChildPrefabInstance(wallPrefab, wallsParent, new Vector3(x, 1, z));
                    CreateChildPrefabInstance(wallPrefab, wallsParent, new Vector3(x, 2, z));
                    CreateChildPrefabInstance(wallPrefab, wallsParent, new Vector3(x, 3, z));
                }
                else if (!isPlayerPlaced)
                {
                    myPlayerObject.transform.SetPositionAndRotation(new Vector3(x, 1, z), Quaternion.identity);
                    isPlayerPlaced = true;
                }

                CreateChildPrefabInstance(floorPrefab, floorParent, new Vector3(x, 0, z));

                if (isRoofNeeded)
                {
                    CreateChildPrefabInstance(ceilingPrefab, wallsParent, new Vector3(x, 4, z));
                }
            }
        }
    }

    bool[,] GenerateMazeData()
    {
        bool[,] data = new bool[mazeSize, mazeSize];

        // Initialize all walls to true
        for (int y = 0; y < mazeSize; y++)
        {
            for (int x = 0; x < mazeSize; x++)
            {
                data[y, x] = true;
            }
        }

        // Clear out walls based on tilesToRemove
        int tilesConsumed = 0;
        int mazeX = 0, mazeY = 0;

        while (tilesConsumed < tilesToRemove)
        {
            int xDirection = 0, yDirection = 0;

            if (Random.value < 0.5)
                xDirection = Random.value < 0.5 ? 1 : -1;
            else
                yDirection = Random.value < 0.5 ? 1 : -1;

            int numSpaceMove = (int)(Random.Range(1, mazeSize - 1));

            for (int i = 0; i < numSpaceMove; i++)
            {
                mazeX = Mathf.Clamp(mazeX + xDirection, 1, mazeSize - 2);
                mazeY = Mathf.Clamp(mazeY + yDirection, 1, mazeSize - 2);

                if (data[mazeX, mazeY])
                {
                    data[mazeX, mazeY] = false;
                    tilesConsumed++;
                }
            }
        }

        return data;
    }

    void CreateChildPrefabInstance(GameObject prefab, GameObject parent, Vector3 spawnPosition)
    {
        var newGameObject = Instantiate(prefab, spawnPosition, Quaternion.identity);
        newGameObject.transform.parent = parent.transform;
    }

    void Update()
    {
        // Check if the player is grounded
        isGrounded = controller.isGrounded;

        // Reset the downward velocity when grounded
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;  // Slight value to keep the player grounded
        }

        // Jumping logic (when the player presses the Jump button, usually spacebar)
        if (isGrounded && Input.GetButtonDown("Jump"))
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);  // Calculate jump velocity
        }

        // Apply gravity
        velocity.y += gravity * Time.deltaTime;

        // Apply movement to the player with gravity and jumping
        controller.Move(velocity * Time.deltaTime);

        // Player movement (forward/backward)
        float moveSpeed = 1f;
        float moveForward = Input.GetAxis("Vertical") * moveSpeed * Time.deltaTime;
        Vector3 move = myPlayerObject.transform.TransformDirection(Vector3.forward * moveForward);
        controller.Move(move);

        // Rotate left and right
        float rotationSpeed = 150f;
        float rotation = Input.GetAxis("Horizontal") * rotationSpeed * Time.deltaTime;
        myPlayerObject.transform.Rotate(0, rotation, 0);
    }
}
