using UnityEngine;

public class DroneMap : MonoBehaviour
{
    public Transform[] PatrolPoints = new Transform[0];
    public Transform PlayerStart;

#if UNITY_EDITOR
    [SerializeField] private bool seeReferences = true;

    private void OnDrawGizmos()
    {
        if (!seeReferences || PatrolPoints == null) return;
        Color original = Gizmos.color;
        Gizmos.color = new Color(0.02f, 0.78f, 0.56f);
        foreach (Transform punto in PatrolPoints)
        {
            if (punto == null) continue;
            Gizmos.DrawSphere(punto.position, 0.38f);
            UnityEditor.Handles.Label(punto.position + Vector3.forward * 1.3f, punto.name);
        }

        if (PlayerStart != null)
        {
            Gizmos.color = new Color(0.67f, 0.32f, 0.94f);
            Gizmos.DrawWireSphere(PlayerStart.position, 0.9f);
            UnityEditor.Handles.Label(PlayerStart.position + Vector3.forward * 1.6f, "J");
        }

        Gizmos.color = original;
    }
#endif
}
