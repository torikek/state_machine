using Godot;

// Man подходит вплотную к шару и выводит сообщения об атаке.
public partial class AttackState : State
{
    [Export] public float AttackInterval { get; set; } = 1.0f;
    private float _attackTimer;

    public override void Enter() => _attackTimer = 0.0f;

    public override void PhysicsUpdate(double delta)
    {
        if (!Entity.HasTarget || Entity.DistanceToTarget > Entity.DetectionRadius)
            Machine.ChangeState(Machine.GetNode<State>("Patrol"));
        else if (Entity.Health <= Entity.LowHealthThreshold)
            Machine.ChangeState(Machine.GetNode<State>("Retreat"));
        else if (Entity.DistanceToTarget > Entity.LeaveAttackDistance)
            Machine.ChangeState(Machine.GetNode<State>("Chase"));
        else
        {
            Entity.MoveToward(Entity.Target.GlobalPosition);
            _attackTimer -= (float)delta;
            if (_attackTimer <= 0.0f)
            {
                GD.Print("Man атакует шар");
                _attackTimer = Mathf.Max(AttackInterval, 0.01f);
            }
        }
    }
}
