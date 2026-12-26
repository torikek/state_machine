using Godot;

/// <summary>Физическое тело сущности, управляемое её состояниями.</summary>
public partial class Man : CharacterBody3D
{
    [Export] public float Gravity { get; set; } = 9.8f;

    /// <summary>Задаёт горизонтальную скорость, сохраняя вертикальную.</summary>
    public void SetHorizontalVelocity(Vector3 velocity)
    {
        Velocity = new Vector3(velocity.X, Velocity.Y, velocity.Z);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!IsOnFloor())
            Velocity += Vector3.Down * Gravity * (float)delta;
        else if (Velocity.Y < 0.0f)
            Velocity = new Vector3(Velocity.X, 0.0f, Velocity.Z);

        MoveAndSlide();
    }
}
