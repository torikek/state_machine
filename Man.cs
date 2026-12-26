using Godot;

//Физическое тело сущности, управляемое её состояниями.
public partial class Man : CharacterBody3D
{
    [Export] public float Gravity { get; set; } = 9.8f;
    [Export] public Node3D Target { get; set; }
    [Export] public float MaxHealth { get; set; } = 100.0f;
    [Export] public float DamageFromBall { get; set; } = 25.0f;
    [Export] public float DamageInterval { get; set; } = 1.0f;
    [Export] public float DetectionRadius { get; set; } = 2.0f;
    [Export] public float AttackDistance { get; set; } = 0.35f;
    [Export] public float LeaveAttackDistance { get; set; } = 0.45f;
    [Export] public float SafeDistance { get; set; } = 0.8f;
    [Export] public float LowHealthThreshold { get; set; } = 50.0f;
    [Export] public float MoveSpeed { get; set; } = 0.35f;
    [Export] public float PatrolRadius { get; set; } = 0.25f;
    [Export] public float RecoverPerSecond { get; set; } = 25.0f;
    [Export] public float MaxRetreatTime { get; set; } = 5.0f;
    [Export] public float MaxRecoverTime { get; set; } = 5.0f;

    public float Health { get; private set; }
    public Vector3 PatrolCenter { get; private set; }
    private float _damageCooldown;

    public bool HasTarget => GodotObject.IsInstanceValid(Target);
    public float DistanceToTarget => HasTarget ? HorizontalDirectionTo(Target.GlobalPosition).Length() : float.PositiveInfinity;

    public override void _Ready()
    {
        Health = MaxHealth;
        PatrolCenter = GlobalPosition;
    }

    public Vector3 HorizontalDirectionTo(Vector3 position)
    {
        Vector3 direction = position - GlobalPosition;
        direction.Y = 0.0f;
        return direction;
    }

    public void MoveToward(Vector3 position)
    {
        SetHorizontalVelocity(HorizontalDirectionTo(position).Normalized() * MoveSpeed);
    }

    public void Heal(double delta)
    {
        Health = Mathf.Min(MaxHealth, Health + RecoverPerSecond * (float)delta);
    }

    //Задаёт горизонтальную скорость, сохраняя вертикальную.
    public void SetHorizontalVelocity(Vector3 velocity)
    {
        Velocity = new Vector3(velocity.X, Velocity.Y, velocity.Z);
    }

    public override void _PhysicsProcess(double delta)
    {
        _damageCooldown = Mathf.Max(0.0f, _damageCooldown - (float)delta);
        if (!IsOnFloor())
            Velocity += Vector3.Down * Gravity * (float)delta;
        else if (Velocity.Y < 0.0f)
            Velocity = new Vector3(Velocity.X, 0.0f, Velocity.Z);

        MoveAndSlide();
        for (int i = 0; i < GetSlideCollisionCount(); i++)
        {
            if (_damageCooldown <= 0.0f && GetSlideCollision(i).GetCollider() == Target)
            {
                Health = Mathf.Max(0.0f, Health - DamageFromBall);
                _damageCooldown = Mathf.Max(DamageInterval, 0.01f);
                GD.Print($"Man получил урон: здоровье {Health:F0}/{MaxHealth:F0}");
                break;
            }
        }
    }
}
