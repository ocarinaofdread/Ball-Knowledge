using UnityEngine;

public class ApplicationManagerReference : MonoBehaviour
{
    public void ChangeToSceneFade(string sceneName)
    {
        FindAnyObjectByType<ApplicationManager>().ChangeToSceneFade(sceneName);
    }

    public void ChangeToEndScene(int results)
    {
        FindAnyObjectByType<ApplicationManager>().ChangeToEndScene(results);
    }

    public void ChangeToScene(string sceneName)
    {
        FindAnyObjectByType<ApplicationManager>().ChangeToScene(sceneName);
    }
}
