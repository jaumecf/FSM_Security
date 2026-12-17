using UnityEngine;

public class ChaseState : IState
{
    private readonly GuardAI _guard;

    public ChaseState(GuardAI guard) => _guard = guard;

    public void Enter()
    {
        _guard.Agent.speed = _guard.chaseSpeed;
        _guard.SetColor(Color.red);

        // REPTE 4.2: Avisa els guàrdies propers en un radi de 15 metres
        _guard.BroadcastRadioAlert(_guard.Sensor.LastKnownPosition);
    }

    public void Tick()
    {
        if (_guard.Sensor.VisibleTarget != null)
        {
            Vector3 targetPos = _guard.Sensor.VisibleTarget.position;
            _guard.Agent.SetDestination(targetPos);

            if (Vector3.Distance(_guard.transform.position, targetPos) <= _guard.attackRange)
                _guard.FSM.ChangeState(_guard.AttackState);
        }
        else
        {
            _guard.FSM.ChangeState(_guard.InvestigateState);
        }
    }

    public void Exit() { }
}