using Godot;

// Восстановление здоровья с ограничением по времени.
public partial class RecoverState : State
{
    private float _elapsed;

    public override void Enter()
    {
        _elapsed = 0.0f;
        Entity.SetHorizontalVelocity(Vector3.Zero);
    }

    public override void PhysicsUpdate(double delta)
    {
        _elapsed += (float)delta;
        Entity.Heal(delta);
        if (Entity.Health < Entity.MaxHealth && _elapsed < Entity.MaxRecoverTime)
            return;

        if (!Entity.HasTarget || Entity.DistanceToTarget > Entity.DetectionRadius)
            Machine.ChangeState(Machine.GetNode<State>("Patrol"));
        else if (Entity.DistanceToTarget <= Entity.AttackDistance)
            Machine.ChangeState(Machine.GetNode<State>("Attack"));
        else
            Machine.ChangeState(Machine.GetNode<State>("Chase"));
    }
}
