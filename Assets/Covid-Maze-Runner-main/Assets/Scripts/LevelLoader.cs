using UnityEngine;
using System.Collections;

public class LevelLoader : MonoBehaviour
{

    public Animator transition;
    public float transitionTime;

    public void Load(Loader.Scene scene)
    {
        if ( scene == Loader.Scene.Level3)
        {
            FindObjectOfType<GameManager>().currentLevel = scene;

            if (scene == Loader.Scene.Level3)
            {
                FindObjectOfType<GameManager>().nextScene = Loader.Scene.Win;
            }
            
        }
        else
        {
            if(scene == Loader.Scene.Menu)
            {
                FindObjectOfType<GameManager>().nextScene = Loader.Scene.Level3;
            }
            else if (scene == Loader.Scene.Win)
            {
                FindObjectOfType<GameManager>().nextScene = Loader.Scene.Menu;
            }
            
        }
        StartCoroutine(LoadLevel(scene));
    }

    IEnumerator LoadLevel(Loader.Scene scene)
    {
        transition.SetTrigger("Start");

        yield return new WaitForSeconds(transitionTime);

        Loader.Load(scene);
    }
}
