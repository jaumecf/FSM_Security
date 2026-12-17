using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(FieldOfViewSensor))]
public class GuardAI : MonoBehaviour, IHearable
{
    [Header("Moviment i Patrulla")]
    public float patrolSpeed = 2.5f;
    public float chaseSpeed = 5.5f;
    public float investigateDuration = 3f;
    public Transform[] waypoints;

    [Header("Combat i Ràdio")]
    public float attackRange = 2.2f;
    public float attackCooldown = 1.2f;
    public float radioRadius = 15f;

    public NavMeshAgent Agent { get; private set; }
    public FieldOfViewSensor Sensor { get; private set; }
    public StateMachine FSM { get; private set; }

    public PatrolState PatrolState { get; private set; }
    public InvestigateState InvestigateState { get; private set; }
    public ChaseState ChaseState { get; private set; }
    public AttackState AttackState { get; private set; }

    private Renderer _renderer;

    private void Awake()
    {
        Agent = GetComponent<NavMeshAgent>();
        Sensor = GetComponent<FieldOfViewSensor>();
        _renderer = GetComponent<Renderer>();

        FSM = new StateMachine();
        PatrolState = new PatrolState(this);
        InvestigateState = new InvestigateState(this);
        ChaseState = new ChaseState(this);
        AttackState = new AttackState(this);
    }

    private void Start() => FSM.ChangeState(PatrolState);

    private void Update() => FSM.Update();

    public void SetColor(Color color)
    {
        if (_renderer != null) _renderer.material.color = color;
    }

    public void OnSoundHeard(Vector3 noiseOrigin)
    {
        if (FSM.CurrentState != ChaseState && FSM.CurrentState != AttackState)
        {
            Sensor.LastKnownPosition = noiseOrigin;
            FSM.ChangeState(InvestigateState);
        }
    }

    public void BroadcastRadioAlert(Vector3 targetPos)
    {
        Collider[] allies = Physics.OverlapSphere(transform.position, radioRadius);
        foreach (Collider col in allies)
        {
            if (col.gameObject == gameObject) continue;

            if (col.TryGetComponent<GuardAI>(out var ally))
            {
                ally.ReceiveRadioAlert(targetPos);
            }
        }
    }

    public void ReceiveRadioAlert(Vector3 targetPos)
    {
        if (FSM.CurrentState != ChaseState && FSM.CurrentState != AttackState)
        {
            Debug.Log($"<color=cyan>{name}:</color> Alerta de ràdio rebuda! Convergint cap a l'objectiu.");
            Sensor.LastKnownPosition = targetPos;
            FSM.ChangeState(InvestigateState);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, radioRadius);
    }
}