using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ApplicationManager : MonoBehaviour
{
    public static ApplicationManager instance;
    [SerializeField] private float fadeTime = 1.0f;
    private CanvasGroup canvasGroup;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        DontDestroyOnLoad(gameObject);

        canvasGroup = GetComponentInChildren<CanvasGroup>();
    }

    public void ChangeToScene(string sceneName)
    {
        SceneManager.LoadSceneAsync(sceneName);
    }

    public void ChangeToSceneFade(string sceneName)
    {
        StartCoroutine(FadeOut(sceneName));
    }

    public void ChangeToEndScene(int results)
    {
        if (results > 0)
        {
            ChangeToSceneFade("WinScene");
        }
        else if (results < 0)
        {
            ChangeToSceneFade("LoseScene");
        }
        else
        {
            ChangeToSceneFade("TiedScene");
        }
    }

    private IEnumerator FadeOut(string sceneName)
    {
        canvasGroup.blocksRaycasts = true;

        float timer = 0.0f;
        while (timer < fadeTime) 
        {
            timer += Time.deltaTime;

            canvasGroup.alpha = Mathf.Lerp(0.0f, 1.0f, timer / fadeTime);

            yield return new WaitForEndOfFrame();
        }

        canvasGroup.alpha = 1.0f;

        LoadSceneThenFadeIn(sceneName);
    }

    private async void LoadSceneThenFadeIn(string sceneName)
    {
        await SceneManager.LoadSceneAsync(sceneName);

        StartCoroutine(FadeIn());
    }

    private IEnumerator FadeIn()
    {
        canvasGroup.blocksRaycasts = false;

        float timer = 0.0f;
        while (timer < fadeTime)
        {
            timer += Time.deltaTime;

            canvasGroup.alpha = Mathf.Lerp(1.0f, 0.0f, timer / fadeTime);

            yield return new WaitForEndOfFrame();
        }

        canvasGroup.alpha = 0.0f;
    }


}
