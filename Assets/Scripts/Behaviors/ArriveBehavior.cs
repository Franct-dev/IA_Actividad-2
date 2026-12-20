using System;
using Unity.Profiling;
using UnityEngine;

public class Arrive : MonoBehaviour, ISteeringBehavior
{
    public Transform Target;
    [SerializeField] private float weight = 1f;
    [SerializeField] private float slowingRadius = 4f;
    [SerializeField] private float stoppingRadius = 0.2f;

    public float Weight => weight;

    public Action OnDestinationReached;

    private bool hasReachedDestination;

    //marcador para el profiler y que sea un poco más fácil debugear
    private static readonly ProfilerMarker arriveMarker = new ProfilerMarker("AI.Arrive");

    public Vector3 GetDesiredVelocity(SteeringController agent)
    {
        //CUIDAO!!!: hay que añadir el using sí o sí
        using ProfilerMarker.AutoScope sample = arriveMarker.Auto();

        if (Target == null)
        {
            return Vector3.zero;
        }
            
        Vector3 direction = Target.position - agent.Position;
        direction.y = 0;

        float distance = direction.magnitude;

        //cuando llega al destino llama al evento para que se le pueda asignar uno nuevo
        if (distance <= stoppingRadius)
        {
            DestinationReached();
            return Vector3.zero;
        }
           
        float speed = agent.MaxSpeed;

        if (distance < slowingRadius)
        {
            speed *= distance / slowingRadius;
        }

        return direction.normalized * speed;
    }

    public void SetTarget(Transform newTarget)
    {
        Target = newTarget;
        hasReachedDestination = false;
    }

    void DestinationReached()
    {
        if (hasReachedDestination == true) return;

        hasReachedDestination = true;
        OnDestinationReached.Invoke();
    }

    private void OnDrawGizmos()
    {
        if (Target == null)
        {
            return;
        }
            
        Gizmos.color = Color.forestGreen;
        Gizmos.DrawWireSphere(Target.position, slowingRadius);
        Gizmos.DrawWireSphere(Target.position, stoppingRadius);
    }
}