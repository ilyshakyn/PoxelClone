using Assets.PoxelClone.Scripts.Game.Infrastructure.Context;
using Assets.PoxelClone.Scripts.Game.Infrastructure.SceneManagement;
using System;

public class LoadSceneState<TScenePayLoad> : IPayloadedState<LoadScenPayLoad<TScenePayLoad>> where TScenePayLoad: IScenePayLoad
{
   
    private readonly SceneLoader sceneLoader;
    private Action onReady;
    public LoadSceneState(BootStrapEntryPoint bootStrapEntryPoint, SceneLoader sceneLoader)
    {
      
        this.sceneLoader = sceneLoader;
    }
    public void Enter(LoadScenPayLoad<TScenePayLoad> payLoad)
    {
        onReady = payLoad.OnSceneReady;
        sceneLoader.Load(payLoad.SceneName, () =>
        {
            var context = SceneContext.Instance;
            context.Initialize(payLoad.ScenePayLoad);

            onReady?.Invoke();
        });
    }

    public void Exit(){}

   
}