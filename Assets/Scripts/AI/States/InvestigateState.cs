using UnityEngine;

public class InvestigateState : IState
{
    private readonly GuardAI _guard;
    private float _waitTimer;

    public InvestigateState(GuardAI guard) => _guard = guard;

    public void Enter()
    {
        _guard.Agent.speed = _guard.patrolSpeed * 1.2f;
        _guard.SetColor(Color.yellow);
        _waitTimer = 0f;
        _guard.Agent.SetDestination(_guard.Sensor.LastKnownPosition);
    }

    public void Tick()
    {
        if (_guard.Sensor.VisibleTarget != null)
        {
            _guard.FSM.ChangeState(_guard.ChaseState);
            return;
        }

        if (!_guard.Agent.pathPending && _guard.Agent.remainingDistance <= 0.8f)
        {
            _guard.transform.Rotate(0, 90f * Time.deltaTime, 0); // Escaneja la zona
            _waitTimer += Time.deltaTime;

            if (_waitTimer >= _guard.investigateDuration)
                _guard.FSM.ChangeState(_guard.PatrolState);
        }
    }

    public void Exit() { }
}