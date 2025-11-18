using UnityEngine.SceneManagement;

public static class Loader
{
    public enum Scene
    {
        StoryLine,
        Level3,
        Menu,
        Win,
        Loose,
    };
    public static void Load(Scene StoryLine)
    {
        SceneManager.LoadScene(StoryLine.ToString());
    }
}
