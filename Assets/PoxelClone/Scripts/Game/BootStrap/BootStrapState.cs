using UnityEngine;
public class BootStrapState : IState
{

    private BootStrapEntryPoint bootStrapEntryPoint;
    public BootStrapState(BootStrapEntryPoint bootStrapEntryPoint)
    {
        this.bootStrapEntryPoint = bootStrapEntryPoint;
    }
    public void Enter()
    {
        bootStrapEntryPoint.EnterState<LoadSceneState<MainMenuScenePayLoad>, LoadScenPayLoad<MainMenuScenePayLoad>>(new LoadScenPayLoad<MainMenuScenePayLoad>()
        {
            SceneName = SceneName.mainMenu,
            ScenePayLoad = new MainMenuScenePayLoad(),
            OnSceneReady = () => 
            {
                bootStrapEntryPoint.EnterState<MainMenuState>();
            }
        });
    }

    
    public void Exit()
    {
    }
}