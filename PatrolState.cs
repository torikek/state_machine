using Godot;

// Движение между двумя точками относительно начального положения.
public partial class PatrolState : State
{
    private int _direction = 1;

    public override void PhysicsUpdate(double delta)
    {
        if (Entity.HasTarget && Entity.DistanceToTarget <= Entity.DetectionRadius)
        {
            Machine.ChangeState(Machine.GetNode<State>("Chase"));
            return;
        }

        Vector3 destination = Entity.PatrolCenter + Vector3.Right * Entity.PatrolRadius * _direction;
        if (Entity.HorizontalDirectionTo(destination).Length() < 0.05f)
        {
            _direction = -_direction;
            destination = Entity.PatrolCenter + Vector3.Right * Entity.PatrolRadius * _direction;
        }
        Entity.MoveToward(destination);
    }
}
