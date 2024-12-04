using System.Collections.Generic;
using UnityEngine;

public class DungeonGenerator : MonoBehaviour
{
    public GameObject floorPrefab;
    public GameObject wallPrefab;
    public GameObject ceilingPrefab;
    public GameObject torchPrefab;
    public GameObject keyPrefab;
    public GameObject doorPrefab;


    public GameObject floorParent;
    public GameObject wallsParent;

    public GameObject myPlayerObject;

    public bool isRoofNeeded = true;

    private int tilesToRemove = 350;
    int mazeSize = 30;

    bool isPlayerPlaced = false;

    bool[,] mapData;

    // Jumping and gravity variables
    public float jumpHeight = 1f;
    public float gravity = -9.81f;
    private Vector3 velocity;
    private bool isGrounded;

    public float groundCheckRadius = 0.5f;
    private LayerMask groundMask;

    private CharacterController controller;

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

        // Place the door at the maze's exit
        float doorYPosition = 0.5f; // Slightly above ground level
        Vector3 doorPosition = new Vector3(mazeSize - 1.5f, doorYPosition, mazeSize - 2); // Align with the wall
        Quaternion doorRotation = Quaternion.Euler(0, 90, 0); // Rotate to face the hallway
        Instantiate(doorPrefab, doorPosition, doorRotation);

        // Place the key randomly in the maze
        PlaceKey();
    }


    // Add the PlaceKey() method here
    void PlaceKey()
    {
        for (int attempts = 0; attempts < 100; attempts++) // Limit attempts to avoid infinite loops
        {
            int x = Random.Range(1, mazeSize - 1);
            int z = Random.Range(1, mazeSize - 1);

            if (!mapData[x, z]) // Check if the position is an open space
            {
                Vector3 keyPosition = new Vector3(x, 1, z); // Adjust height as needed
                Instantiate(keyPrefab, keyPosition, Quaternion.identity);
                break;
            }
        }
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
        int interval = 1; // Adjust as needed, e.g., 2 or 3
        float placementProbability = 0.6f; // 60% chance to place a torch on eligible walls

        // Skip placing torches near the door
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
            return; // Skip placing torches if not a clear X or Z wall
        }

        Vector3 torchPosition = new Vector3(x, 0, z) + wallOffset;

        GameObject newTorch = Instantiate(torchPrefab, torchPosition, rotation);
        newTorch.transform.parent = wallsParent.transform;
    }







    void CreateChildPrefabInstance(GameObject prefab, GameObject parent, Vector3 spawnPosition)
    {
        var newGameObject = Instantiate(prefab, spawnPosition, Quaternion.identity);
        newGameObject.transform.parent = parent.transform; // Parent to the specified GameObject
    }

    void CreateChildPrefabInstanceWithRotation(GameObject prefab, GameObject parent, Vector3 spawnPosition, Quaternion rotation)
    {
        var newGameObject = Instantiate(prefab, spawnPosition, rotation);
        newGameObject.transform.parent = parent.transform; // Parent to the specified GameObject
    }

    Vector3 RandomTorchOffset()
    {
        // Add slight variation to torch placement
        float offsetX = Random.Range(-0.1f, 0.1f); // Small horizontal adjustment
        float offsetZ = Random.Range(-0.1f, 0.1f); // Small depth adjustment
        return new Vector3(offsetX, 0, offsetZ);
    }

    void Update()
    {
        isGrounded = Physics.CheckSphere(myPlayerObject.transform.position + Vector3.down * ((controller.height / 2) + 0.1f), groundCheckRadius, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        if (isGrounded && Input.GetButtonDown("Jump"))
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        float moveSpeed = 2f;
        float moveForward = Input.GetAxis("Vertical") * moveSpeed * Time.deltaTime;
        Vector3 move = myPlayerObject.transform.TransformDirection(Vector3.forward * moveForward);
        controller.Move(move);

        float rotationSpeed = 150f;
        float rotation = Input.GetAxis("Horizontal") * rotationSpeed * Time.deltaTime;
        myPlayerObject.transform.Rotate(0, rotation, 0);
    }

    void OnDrawGizmos()
    {
        if (controller != null && myPlayerObject != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(myPlayerObject.transform.position + Vector3.down * (controller.height / 2), groundCheckRadius);
        }
    }
}
