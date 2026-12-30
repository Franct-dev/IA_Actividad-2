using UnityEngine;

public class MovingBlock : MonoBehaviour
{
    public Transform PointA;
    public Transform PointB;
    [Min(0)] public float Speed = 2f;

    private Rigidbody rb;
    private float path;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (PointA == null || PointB == null)
        {
            enabled = false;
            return;
        }

        rb.useGravity = false;
        rb.isKinematic = true;
        rb.position = PointA.position;
        path = 0f;
    }

    private void FixedUpdate()
    {
        Vector3 a = PointA.position;
        Vector3 b = PointB.position;
        float longitude = (b - a).magnitude;
        if (longitude < 0.0001f || Speed <= 0f) return;

        path = Mathf.Repeat(path + Speed * Time.fixedDeltaTime, 2f * longitude);
        float movement = Mathf.PingPong(path, longitude) / longitude;
        rb.MovePosition(Vector3.Lerp(a, b, movement));
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (PointA == null || PointB == null) return;
        Color original = Gizmos.color;
        Gizmos.color = new Color(1f, 0.41f, 0.05f);
        Gizmos.DrawLine(PointA.position, PointB.position);
        Gizmos.DrawWireCube(PointA.position, transform.lossyScale);
        Gizmos.DrawWireCube(PointB.position, transform.lossyScale);
        Gizmos.color = original;
    }
#endif
}
