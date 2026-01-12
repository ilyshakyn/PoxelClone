using System;
using System.Collections;
using System.Collections.Generic;
using Assets.PoxelClone.Scripts.Game.Infrastructure.SceneManagement;
using UnityEngine;


public class BootStrapEntryPoint : MonoBehaviour, ICoroutineRunner
{
    private GameStateMachine gameStateMachine;
    private void Awake()
    {
       DontDestroyOnLoad(gameObject);


        var sceneLoader = new SceneLoader(this);

        var states = new Dictionary<Type, IExitableState>
        {
            [typeof(BootStrapState)] = new BootStrapState(this),
            [typeof(LoadSceneState<IScenePayLoad>)] = new LoadSceneState<IScenePayLoad>(this, sceneLoader),
            [typeof(MainMenuState)] = new MainMenuState(this),
            [typeof(GameLoopState)] = new GameLoopState(),
        };

        gameStateMachine = new GameStateMachine(states);
        gameStateMachine.Enter<BootStrapState>();
    }

    void ICoroutineRunner.StartCoroutine(IEnumerator coroutine)
    {
        StartCoroutine(coroutine);
    }

    public void EnterState<TState>() where TState : class,IState
    {
        gameStateMachine.Enter<TState>();
    }

    public void EnterState<TState,TPayLoad>(TPayLoad payLoad) where TState : class, IPayloadedState<TPayLoad>
    {
        gameStateMachine.Enter<TState, TPayLoad>(payLoad);
    }

   
}
