using UnityEngine;
using Unity.Profiling;

public class ObstacleAvoidance : MonoBehaviour, ISteeringBehavior
{
    [SerializeField] private float weight = 3f;
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private float detectionDistance = 3f;
    [SerializeField] private float sphereRadius = 0.55f;
    [SerializeField] private float sideAngle = 60f;
    [SerializeField] private float avoidanceDuration = 0.3f;

    //optimización nº1: reducción de la frecuencia de detección de obstáculos

    //cada cuantos steps de físicas va a comprobar si tiene un obstáculo delante
    [SerializeField, Min(1)] private int detectionInterval = 3;

    //contador de los pasos que se tiene que saltar
    private int stepsToSkip;

    private Vector3 avoidanceDirection;
    private float avoidanceEndTime;

    public float Weight => weight;

    //marcador para el profiler y que sea un poco más fácil debugear
    private static readonly ProfilerMarker avoidanceMarker = new ProfilerMarker("AI.ObstacleAvoidance");

    public Vector3 GetDesiredVelocity(SteeringController agent)
    {
        //CUIDAO!!!: hay que añadir el using sí o sí
        using ProfilerMarker.AutoScope sample = avoidanceMarker.Auto();

        //comprobar si tiene que saltarse el paso de físicas o no
        if (stepsToSkip > 0)
        {
            stepsToSkip--;
            return Vector3.zero;
        }

        Vector3 origin = agent.Position;
        Vector3 forward = agent.Velocity.sqrMagnitude > 0.01f ? agent.Velocity.normalized : transform.forward;

        forward.y = 0;
        forward.Normalize();

        float frontDistance = GetDistanceAvailable(origin, forward, out RaycastHit frontHit);

        if (Time.fixedTime < avoidanceEndTime)
        {
            return avoidanceDirection * agent.MaxSpeed;
        }

        //si no detecta nada con el sphere cast, inicia el contador de saltarse pasos
        if (frontDistance >= detectionDistance)
        {
            stepsToSkip = detectionInterval - 1;
            return Vector3.zero;
        }
            
        Vector3 left = Quaternion.AngleAxis(-sideAngle, Vector3.up) * forward;
        Vector3 right = Quaternion.AngleAxis(sideAngle, Vector3.up) * forward;
        float leftDistance = GetDistanceAvailable(origin, left, out _);
        float rightDistance = GetDistanceAvailable(origin, right, out _);

        if (Mathf.Abs(leftDistance - rightDistance) < 0.05f)
        {
            Vector3 dirToObstacle = frontHit.collider.bounds.center - origin;
            float side = Vector3.Dot(dirToObstacle, agent.transform.right);
            avoidanceDirection = side >= 0 ? left : right;
        }
        else
        {
            avoidanceDirection = leftDistance > rightDistance ? left : right;
        }

        avoidanceEndTime = Time.fixedTime + avoidanceDuration;

        return avoidanceDirection * agent.MaxSpeed;
    }

    private float GetDistanceAvailable(Vector3 origin, Vector3 direction, out RaycastHit hit)
    {
        bool detected = Physics.SphereCast(origin, sphereRadius, direction, out hit, detectionDistance, obstacleLayer);
        Debug.DrawRay(origin, direction * detectionDistance, detected ? Color.red : Color.green);

        return detected ? hit.distance : detectionDistance;
    }

    private void OnDrawGizmos()
    {
        if (Time.time < avoidanceEndTime)
        {
            Gizmos.color = Color.turquoise;
            Gizmos.DrawRay(transform.position, avoidanceDirection * detectionDistance);
        }

        //se desvía un poco al no ser exactamente el mismo forward que se calcula con el steering completo, pero permite ver el rango de detección ya que sólo con el rayo cuesta mucho
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position + transform.forward * detectionDistance, sphereRadius);
    }
}