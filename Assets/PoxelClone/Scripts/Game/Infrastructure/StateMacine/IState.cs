using System.Collections;

public interface IExitableState
{
    void Exit();
}

public interface IState : IExitableState
{
    void Enter();
}

public interface IPayloadedState<TPayLoad> : IExitableState
{
    void Enter(TPayLoad payload);
}

public interface ISceneAwareState
{
    void OnSceneReady();
}

