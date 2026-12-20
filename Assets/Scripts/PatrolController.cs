using Unity.Profiling;
using UnityEngine;

public class PatrolController : MonoBehaviour
{
    [SerializeField] private Arrive arrive;

    private Transform[] patrolPoints;
    private int currentPointIndex = -1;

    //marcador para el profiler y que sea un poco más fácil debugear
    private static readonly ProfilerMarker nextPointMarker = new ProfilerMarker("AI.SelectNextPoint");

    private void OnEnable()
    {
        arrive.OnDestinationReached += SelectNextPoint;
    }

    private void OnDisable()
    {
        arrive.OnDestinationReached -= SelectNextPoint;
    }

    public void Initialize(Transform[] points)
    {
        patrolPoints = points;
        currentPointIndex = -1;

        SelectNextPoint();
    }

    private void SelectNextPoint()
    {
        //CUIDAO!!!: hay que añadir el using sí o sí
        using ProfilerMarker.AutoScope sample = nextPointMarker.Auto();

        if (patrolPoints == null || patrolPoints.Length < 2) return;

        int numberOfPoints = patrolPoints.Length;

        //truquillo bien chingón para que no repita el anterior punto de patrulla sin tener que añadir un while ni una lista
        if (currentPointIndex == -1)
        {
            currentPointIndex = Random.Range(0, numberOfPoints);
        }    
        else
        {
            currentPointIndex = (currentPointIndex + Random.Range(1, numberOfPoints)) % numberOfPoints;
        }
            
        arrive.SetTarget(patrolPoints[currentPointIndex]);
    }
}