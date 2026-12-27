using Unity.Profiling;
using UnityEngine;

public class SteeringController : MonoBehaviour
{
    public bool CanMove = false;
    public float MaxSpeed = 4;
    [SerializeField] private float rotationSmoothing = 8;
    [SerializeField] private float maxForce = 12;
    [SerializeField] private float responseTime = 0.25f;

    private Rigidbody rb;
    private ISteeringBehavior[] behaviors;

    public Vector3 Position => rb.position;
    public Vector3 Velocity => rb.linearVelocity;


    //marcador para el profiler y que sea un poco más fácil debugear
    private static readonly ProfilerMarker steeringMarker = new ProfilerMarker("AI.SteeringController");

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        behaviors = GetComponents<ISteeringBehavior>();
    }

    public void UpdateSteering()
    {
        if(CanMove == false)
        {
            return;
        }

        //CUIDAO!!!: hay que añadir el using sí o sí
        using ProfilerMarker.AutoScope sample = steeringMarker.Auto();

        Vector3 combinedVelocity = Vector3.zero;
        float desiredSpeedSqr = 0f;

        foreach (ISteeringBehavior behavior in behaviors)
        {
            if (behavior.Weight <= 0)
            {
                continue;
            }
                
            Vector3 desired = behavior.GetDesiredVelocity(this);
            desired.y = 0;

            combinedVelocity += desired * behavior.Weight;

            desiredSpeedSqr = Mathf.Max(desiredSpeedSqr, desired.sqrMagnitude);
        }

        float desiredSpeed = Mathf.Sqrt(desiredSpeedSqr);
        Vector3 desiredVelocity = combinedVelocity.normalized * desiredSpeed;
        desiredVelocity = Vector3.ClampMagnitude(desiredVelocity, MaxSpeed);

        Vector3 steering = GetSteering(desiredVelocity);
        steering = Vector3.ClampMagnitude(steering, maxForce);

        Vector3 velocity = Velocity + steering * Time.fixedDeltaTime;
        velocity.y = 0;
        velocity = Vector3.ClampMagnitude(velocity, MaxSpeed);

        rb.linearVelocity = velocity;

        if (velocity.sqrMagnitude > 0.01f)
        {
            Quaternion rotation = Quaternion.LookRotation(velocity.normalized);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, rotation, Time.fixedDeltaTime * rotationSmoothing));
        }
    }

    private Vector3 GetSteering(Vector3 desiredVelocity)
    {
        return (desiredVelocity - Velocity) / Mathf.Max(responseTime, 0.01f);
    }
}