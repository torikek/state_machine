using Godot;

// Отступление до безопасной дистанции или истечения времени.
public partial class RetreatState : State
{
    private float _elapsed;
    public override void Enter() => _elapsed = 0.0f;

    public override void PhysicsUpdate(double delta)
    {
        _elapsed += (float)delta;
        if (!Entity.HasTarget || Entity.DistanceToTarget >= Entity.SafeDistance || _elapsed >= Entity.MaxRetreatTime)
        {
            Machine.ChangeState(Machine.GetNode<State>("Recover"));
            return;
        }

        Vector3 away = -Entity.HorizontalDirectionTo(Entity.Target.GlobalPosition).Normalized();
        if (away == Vector3.Zero)
            away = Vector3.Right;
        Entity.SetHorizontalVelocity(away * Entity.MoveSpeed);
    }
}
