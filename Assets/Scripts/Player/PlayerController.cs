using UnityEngine;

public class PlayerTestController : MonoBehaviour
{
    [Header("Moviment")]
    public float walkSpeed = 4f;
    public float runSpeed = 8f;

    [Header("Soroll")]
    public float noiseRadius = 12f;

    private void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        bool isRunning = Input.GetKey(KeyCode.LeftShift);

        float speed = isRunning ? runSpeed : walkSpeed;
        Vector3 move = new Vector3(h, 0, v).normalized * speed * Time.deltaTime;
        transform.Translate(move, Space.World);

        // Emet soroll en córrer (Shift) o prémer la tecla E
        if ((isRunning && move.sqrMagnitude > 0.001f) || Input.GetKeyDown(KeyCode.E))
        {
            EmitNoise();
        }
    }

    private void EmitNoise()
    {
        Collider[] listeners = Physics.OverlapSphere(transform.position, noiseRadius);
        foreach (Collider col in listeners)
        {
            if (col.TryGetComponent<IHearable>(out var hearable))
            {
                hearable.OnSoundHeard(transform.position);
            }
        }
        Debug.Log("<color=yellow>Player:</color> Soroll emès!");
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, noiseRadius);
    }
}