using UnityEngine;

public class FieldOfViewSensor : MonoBehaviour
{
    [Header("Paràmetres de Visió")]
    public float viewRadius = 11f;
    [Range(0, 360)] public float viewAngle = 90f;

    [Header("Màscares de Capes")]
    public LayerMask targetMask;
    public LayerMask obstacleMask;

    public Transform VisibleTarget { get; private set; }
    public Vector3 LastKnownPosition { get; set; }

    private void Update()
    {
        VisibleTarget = null;
        Collider[] hits = Physics.OverlapSphere(transform.position, viewRadius, targetMask);

        foreach (Collider col in hits)
        {
            Vector3 dir = (col.transform.position - transform.position).normalized;

            if (Vector3.Angle(transform.forward, dir) < viewAngle / 2f)
            {
                float dist = Vector3.Distance(transform.position, col.transform.position);
                if (!Physics.Raycast(transform.position, dir, dist, obstacleMask))
                {
                    VisibleTarget = col.transform;
                    LastKnownPosition = col.transform.position;
                    break;
                }
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = VisibleTarget != null ? Color.red : Color.green;
        Gizmos.DrawWireSphere(transform.position, viewRadius);

        Vector3 left = Quaternion.Euler(0, -viewAngle / 2f, 0) * transform.forward * viewRadius;
        Vector3 right = Quaternion.Euler(0, viewAngle / 2f, 0) * transform.forward * viewRadius;
        Gizmos.DrawLine(transform.position, transform.position + left);
        Gizmos.DrawLine(transform.position, transform.position + right);
    }
}