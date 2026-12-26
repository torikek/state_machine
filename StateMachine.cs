using Godot;

// Хранит активное состояние и выполняет переходы по запросу состояний
public partial class StateMachine : Node
{
    [Export] public State InitialState { get; set; }

    public Man Entity { get; private set; }
    public State CurrentState { get; private set; }

    public override void _Ready()
    {
        Entity = GetParent() as Man;
        if (Entity == null)
        {
            GD.PushError("StateMachine должен быть дочерним узлом Man.");
            SetPhysicsProcess(false);
            return;
        }

        foreach (Node child in GetChildren())
        {
            if (child is State state)
                state.Initialize(this);
        }

        if (InitialState != null)
            ChangeState(InitialState);
    }

    public override void _PhysicsProcess(double delta)
    {
        CurrentState?.PhysicsUpdate(delta);
    }

    // Завершает текущее состояние и запускает указанное дочернее состояние
    public void ChangeState(State nextState)
    {
        if (Entity == null || nextState == null || nextState.GetParent() != this)
        {
            GD.PushError("Новое состояние должно быть дочерним узлом готовой StateMachine.");
            return;
        }

        if (nextState == CurrentState)
            return;

        CurrentState?.Exit();
        CurrentState = nextState;
        GD.Print($"Состояние Man: {CurrentState.Name}");
        CurrentState.Enter();
    }
}
