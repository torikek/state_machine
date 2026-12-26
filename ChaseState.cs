using Godot;

// Преследование цели до дистанции атаки.
public partial class ChaseState : State
{
    public override void PhysicsUpdate(double delta)
    {
        if (!Entity.HasTarget || Entity.DistanceToTarget > Entity.DetectionRadius)
            Machine.ChangeState(Machine.GetNode<State>("Patrol"));
        else if (Entity.Health <= Entity.LowHealthThreshold)
            Machine.ChangeState(Machine.GetNode<State>("Retreat"));
        else if (Entity.DistanceToTarget <= Entity.AttackDistance)
            Machine.ChangeState(Machine.GetNode<State>("Attack"));
        else
            Entity.MoveToward(Entity.Target.GlobalPosition);
    }
}
