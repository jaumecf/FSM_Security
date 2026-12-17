using UnityEngine;

public class PatrolState : IState
{
    private readonly GuardAI _guard;
    private int _wpIndex = 0;

    public PatrolState(GuardAI guard) => _guard = guard;

    public void Enter()
    {
        _guard.Agent.speed = _guard.patrolSpeed;
        _guard.SetColor(Color.green);
        if (_guard.waypoints.Length > 0)
            _guard.Agent.SetDestination(_guard.waypoints[_wpIndex].position);
    }

    public void Tick()
    {
        if (_guard.Sensor.VisibleTarget != null)
        {
            _guard.FSM.ChangeState(_guard.ChaseState);
            return;
        }

        if (_guard.waypoints.Length == 0) return;

        if (!_guard.Agent.pathPending && _guard.Agent.remainingDistance <= 0.6f)
        {
            _wpIndex = (_wpIndex + 1) % _guard.waypoints.Length;
            _guard.Agent.SetDestination(_guard.waypoints[_wpIndex].position);
        }
    }

    public void Exit() { }
}