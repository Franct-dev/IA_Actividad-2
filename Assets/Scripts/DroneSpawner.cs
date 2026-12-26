using System.Collections.Generic;
using UnityEngine;

public class DroneSpawner : MonoBehaviour
{
    [SerializeField] private DroneMap droneMap;
    [SerializeField] private PatrolController dronePrefab;
    [SerializeField] private Transform dronesParent;
    [SerializeField] private int numberOfDrones = 50;
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private float spawnSpacing = 3f;
    [SerializeField] private float spawnRadius = 1.2f;
    [SerializeField] private DroneManager droneManager;

    private List<Vector3> spawnPositions = new();
    private List<SteeringController> spawnedDrones = new();

    private void Start()
    {
        GenerateSpawnPositions();

        if (numberOfDrones > spawnPositions.Count)
        {
            return;
        }

        SpawnDrones();
    }

    void SpawnDrones()
    {
        for (int i = 0; i < numberOfDrones; i++)
        {
            Vector3 spawnPos = GetSpawnPosition();
            PatrolController drone = Instantiate(dronePrefab, spawnPos, Quaternion.identity, dronesParent);
            drone.Initialize(droneMap.PatrolPoints);
            droneManager.AddDrone(drone.GetComponent<SteeringController>());
        }
    }

    void GenerateSpawnPositions()
    {
        spawnPositions.Clear();

        if (spawnSpacing <= 0f) return;

        for (float z = -33; z <= 33; z += spawnSpacing)
        {
            for (float x = -48; x <= 48; x += spawnSpacing)
            {
                Vector3 pos = new Vector3(x, 2f, z);

                if (Physics.CheckSphere(pos, spawnRadius, obstacleMask)) continue;

                //if ((pos - droneMap.PlayerStart.position).sqrMagnitude < 16) continue;

                spawnPositions.Add(pos);
            }
        }
    }

    Vector3 GetSpawnPosition()
    {
        int index = Random.Range(0, spawnPositions.Count);

        Vector3 position = spawnPositions[index];

        spawnPositions.RemoveAt(index);

        return position;
    }
}