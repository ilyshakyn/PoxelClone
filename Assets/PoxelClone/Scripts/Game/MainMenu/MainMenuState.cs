using System.Diagnostics;

public class MainMenuState : IState
{
    private readonly BootStrapEntryPoint bootStrapEntryPoint;
    public MainMenuState(BootStrapEntryPoint bootStrapEntryPoint)
    {
        this.bootStrapEntryPoint = bootStrapEntryPoint;
    }

    public void Enter()
    {
        UnityEngine.Debug.Log("Main Menu Enter");
    }

    public void StartGame()
    {
        bootStrapEntryPoint.EnterState<LoadSceneState<GamePlayPayLoad>, LoadScenPayLoad<GamePlayPayLoad>>(new LoadScenPayLoad<GamePlayPayLoad>()
        {
            SceneName = SceneName.gamePlay,
            ScenePayLoad = new GamePlayPayLoad()
            {
                LevelId = 1
            },
            OnSceneReady = () => 
            {
                bootStrapEntryPoint.EnterState<GameLoopState>();
            }
      });
    }

    public void Exit()
    {
     
    }
}