using System;

public interface IScenePayLoad
{

}

public sealed class MainMenuScenePayLoad: IScenePayLoad
{
   
}
public sealed class GamePlayPayLoad : IScenePayLoad
{
    public int LevelId { get; set; }
}


public class LoadScenPayLoad<TScenePayLoad> where TScenePayLoad : IScenePayLoad
{
    public string SceneName { get; set; }
    public TScenePayLoad ScenePayLoad { get; set; }
    public Action OnSceneReady { get; set; }
}