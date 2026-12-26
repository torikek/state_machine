using Godot;
/// <summary>Базовый класс отдельного состояния сущности.</summary>
public abstract partial class State : Node
{
    protected StateMachine Machine { get; private set; }
    protected Man Entity => Machine.Entity;

    internal void Initialize(StateMachine machine)
    {
        Machine = machine;
    }

    public virtual void Enter() { }
    public virtual void PhysicsUpdate(double delta) { }
    public virtual void Exit() { }
}
