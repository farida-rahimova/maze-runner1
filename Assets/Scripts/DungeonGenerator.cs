using System.Collections.Generic;
using UnityEngine;

public class DungeonGenerator : MonoBehaviour
{
    public GameObject floorPrefab;
    public GameObject wallPrefab;
    public GameObject ceilingPrefab;
    public GameObject torchPrefab;
    public GameObject crystalPrefab;
    public GameObject portalPrefab; // Replacing doorPrefab

    public GameObject floorParent;
    public GameObject wallsParent;

    public GameObject myPlayerObject;

    public bool isRoofNeeded = true;

    private int tilesToRemove = 350;
    int mazeSize = 30;

    bool isPlayerPlaced = false;

    bool[,] mapData;

    // Movement and gravity variables
    public float jumpHeight = 1f;
    public float gravity = -9.81f;
    private Vector3 velocity;
    private bool isGrounded;

    public float groundCheckRadius = 0.5f;
    private LayerMask groundMask;

    private CharacterController controller;

    // Movement-related settings
    public float moveSpeed = 2f;
    public float rotationSpeed = 150f;

    private bool isCrystalPlaced = false; // To ensure only one crystal is placed

    void Start()
    {
        mapData = GenerateMazeData();

        controller = myPlayerObject.GetComponent<CharacterController>();
        groundMask = LayerMask.GetMask("Ground");

        for (int z = 0; z < mazeSize; z++)
        {
            for (int x = 0; x < mazeSize; x++)
            {
                if (mapData[x, z])
                {
                    // Create walls
                    CreateChildPrefabInstance(wallPrefab, wallsParent, new Vector3(x, 1, z));
                    CreateChildPrefabInstance(wallPrefab, wallsParent, new Vector3(x, 2, z));
                    CreateChildPrefabInstance(wallPrefab, wallsParent, new Vector3(x, 3, z));

                    // Place torches on walls
                    PlaceTorchesOnWall(x, z);
                }
                else if (!isPlayerPlaced)
                {
                    // Place the player in the first open space
                    myPlayerObject.transform.SetPositionAndRotation(new Vector3(x, 1, z), Quaternion.identity);
                    isPlayerPlaced = true;
                }

                // Create floor
                CreateChildPrefabInstance(floorPrefab, floorParent, new Vector3(x, 0, z));

                // Optionally create a roof
                if (isRoofNeeded)
                {
                    CreateChildPrefabInstance(ceilingPrefab, wallsParent, new Vector3(x, 4, z));
                }
            }
        }

        // Place the portal at the maze's exit
        float portalYPosition = 0.5f; // Slightly above ground level
        Vector3 portalPosition = new Vector3(mazeSize - 2f, portalYPosition, mazeSize - 1.5f); // Adjusted position
        Quaternion portalRotation = Quaternion.Euler(0, 180, 0); // Rotated to face outward
        Instantiate(portalPrefab, portalPosition, portalRotation);
        Debug.Log($"Portal instantiated at position: {portalPosition} with rotation: {portalRotation}");

        // Place the crystal randomly in the maze
        PlaceCrystal();
    }

    void Update()
    {
        // Movement logic
        isGrounded = Physics.CheckSphere(myPlayerObject.transform.position + Vector3.down * ((controller.height / 2) + 0.1f), groundCheckRadius, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        if (isGrounded && Input.GetButtonDown("Jump"))
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // Apply gravity
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // Move the player forward/backward
        float moveForward = Input.GetAxis("Vertical") * moveSpeed * Time.deltaTime;
        Vector3 move = myPlayerObject.transform.TransformDirection(Vector3.forward * moveForward);
        controller.Move(move);

        // Rotate the player left/right
        float rotation = Input.GetAxis("Horizontal") * rotationSpeed * Time.deltaTime;
        myPlayerObject.transform.Rotate(0, rotation, 0);
    }

    void PlaceCrystal()
    {
        if (isCrystalPlaced) return;

        int maxAttempts = 100; // Limit attempts to avoid infinite loops
        float minDistanceFromPlayer = 5f; // Minimum distance from the player
        float minDistanceFromPortal = 5f; // Minimum distance from the portal

        // Get the player's position
        Vector3 playerPosition = myPlayerObject.transform.position;

        // Get the portal's position (find the portal in the scene)
        Vector3 portalPosition = FindObjectOfType<Portal>().transform.position;

        for (int attempts = 0; attempts < maxAttempts; attempts++)
        {
            int x = Random.Range(1, mazeSize - 1);
            int z = Random.Range(1, mazeSize - 1);

            // Ensure the selected position is not a wall
            if (!mapData[x, z])
            {
                Vector3 potentialPosition = new Vector3(x, 1, z); // Adjust height if necessary

                // Calculate distances
                float distanceToPlayer = Vector3.Distance(potentialPosition, playerPosition);
                float distanceToPortal = Vector3.Distance(potentialPosition, portalPosition);

                // Check if the position is far enough from both the player and the portal
                if (distanceToPlayer >= minDistanceFromPlayer && distanceToPortal >= minDistanceFromPortal)
                {
                    // Instantiate the crystal
                    GameObject crystal = Instantiate(crystalPrefab, potentialPosition, Quaternion.identity);

                    // Dynamically assign the tag
                    crystal.tag = "Grabbable";

                    // Add the CrystalPickup script
                    crystal.AddComponent<CrystalPickup>();


                    isCrystalPlaced = true;
                    Debug.Log($"Crystal placed at ({x}, {z}), far from player and portal.");
                    return;
                }
            }
        }

        Debug.LogError("Failed to place the crystal far enough from the player and portal after 100 attempts.");
    }

    bool[,] GenerateMazeData()
    {
        bool[,] data = new bool[mazeSize, mazeSize];

        for (int y = 0; y < mazeSize; y++)
        {
            for (int x = 0; x < mazeSize; x++)
            {
                data[y, x] = true;
            }
        }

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

    void PlaceTorchesOnWall(int x, int z)
    {
        int interval = 1;
        float placementProbability = 0.6f;

        if (Mathf.Abs(x - (mazeSize - 1.5f)) < 2 && Mathf.Abs(z - (mazeSize - 2)) < 2) return;

        if (((x % interval != 0) && (z % interval != 0)) || Random.value > placementProbability) return;

        bool isWallOnX = (z > 0 && !mapData[x, z - 1]) || (z < mazeSize - 1 && !mapData[x, z + 1]);
        bool isWallOnZ = (x > 0 && !mapData[x - 1, z]) || (x < mazeSize - 1 && !mapData[x + 1, z]);

        Vector3 wallOffset = Vector3.zero;
        Quaternion rotation = Quaternion.identity;

        float blockThickness = 0.5f;
        float extraOffset = 0.05f;
        float torchHeight = 1f;

        if (isWallOnX)
        {
            if (z > 0 && !mapData[x, z - 1])
            {
                wallOffset = new Vector3(0, torchHeight, -blockThickness - extraOffset);
                rotation = Quaternion.Euler(0, 0, 0);
            }
            else if (z < mazeSize - 1 && !mapData[x, z + 1])
            {
                wallOffset = new Vector3(0, torchHeight, blockThickness + extraOffset);
                rotation = Quaternion.Euler(0, 180, 0);
            }
        }
        else if (isWallOnZ)
        {
            if (x > 0 && !mapData[x - 1, z])
            {
                wallOffset = new Vector3(-blockThickness - extraOffset, torchHeight, 0);
                rotation = Quaternion.Euler(0, 90, 0);
            }
            else if (x < mazeSize - 1 && !mapData[x + 1, z])
            {
                wallOffset = new Vector3(blockThickness + extraOffset, torchHeight, 0);
                rotation = Quaternion.Euler(0, -90, 0);
            }
        }
        else
        {
            return;
        }

        Vector3 torchPosition = new Vector3(x, 0, z) + wallOffset;

        GameObject newTorch = Instantiate(torchPrefab, torchPosition, rotation);
        newTorch.transform.parent = wallsParent.transform;
        // Assign the "Torch" tag to the new torch
        newTorch.tag = "Torch";
    }

    void CreateChildPrefabInstance(GameObject prefab, GameObject parent, Vector3 spawnPosition)
    {
        var newGameObject = Instantiate(prefab, spawnPosition, Quaternion.identity);
        newGameObject.transform.parent = parent.transform;
    }
}
