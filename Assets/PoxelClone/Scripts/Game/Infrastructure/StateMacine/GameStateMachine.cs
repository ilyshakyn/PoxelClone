using System.Collections.Generic;
using System;
public class GameStateMachine 
{
 
    private readonly Dictionary<Type, IExitableState> states;
    private IExitableState activeState;

    public GameStateMachine(Dictionary<Type, IExitableState> states)
    {
        this.states = states;
    }

    public void Enter<TState>() where TState : class, IState
    {
       var state = ChangeState<TState>();
       state.Enter();
    }

    public void Enter<TState, TPayload>(TPayload payload) where TState : class, IPayloadedState<TPayload>
    {
        var state = ChangeState<TState>();
        state.Enter(payload);
    }

    private TState ChangeState<TState>() where TState: class, IExitableState
    {
        activeState?.Exit();

        var state = states[typeof(TState)] as TState;

        activeState = state;
        return state;
    }
}
