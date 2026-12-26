using UnityEngine;
using System.Collections.Generic;

public class DroneManager : MonoBehaviour
{
    private List<SteeringController> drones = new();

    public void AddDrone(SteeringController drone)
    {
        drones.Add(drone);
    }

    private void FixedUpdate()
    {
        foreach (SteeringController drone in drones)
        {
            drone.UpdateSteering();
        }
    }
}
