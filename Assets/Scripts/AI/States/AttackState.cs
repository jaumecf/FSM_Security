using UnityEngine;

public class AttackState : IState
{
    private readonly GuardAI _guard;
    private float _attackTimer;

    public AttackState(GuardAI guard) => _guard = guard;

    public void Enter()
    {
        _guard.Agent.isStopped = true;
        _guard.SetColor(Color.magenta);
        _attackTimer = 0f;
    }

    public void Tick()
    {
        if (_guard.Sensor.VisibleTarget == null)
        {
            _guard.FSM.ChangeState(_guard.InvestigateState);
            return;
        }

        float dist = Vector3.Distance(_guard.transform.position, _guard.Sensor.VisibleTarget.position);
        if (dist > _guard.attackRange)
        {
            _guard.FSM.ChangeState(_guard.ChaseState);
            return;
        }

        _guard.transform.LookAt(_guard.Sensor.VisibleTarget.position);
        _attackTimer += Time.deltaTime;
        if (_attackTimer >= _guard.attackCooldown)
        {
            _attackTimer = 0f;
            Debug.Log($"<color=red>{_guard.name}:</color> ATACANT el jugador!");
        }
    }

    public void Exit()
    {
        _guard.Agent.isStopped = false;
    }
}