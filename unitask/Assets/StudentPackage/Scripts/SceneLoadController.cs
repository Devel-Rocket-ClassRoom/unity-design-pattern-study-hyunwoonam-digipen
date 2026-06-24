using Cysharp.Threading.Tasks;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneLoadController : MonoBehaviour
{
    public Button loadSceneButton;
    public Slider progressSlide;
    public TMP_Text progressText;

    public FadeController fadeController;

    public string targetSceneName;
    public float minimumLoadTime = 2f;
    private bool isLoading = false;

    private void Start()
    {
        loadSceneButton.onClick.AddListener(OnLoadSceneClicked);

        fadeController = FindFirstObjectByType<FadeController>();

        gameObject.SetActive(false);
    }

    private void OnLoadSceneClicked()
    {
        LoadSceneWithFadeAsync().Forget();
    }

    private async UniTask LoadSceneWithFadeAsync()
    {
        progressSlide.value = 0f;
        progressText.text = $"로딩중 ....0%";

        await fadeController.FadeOut();

        gameObject.SetActive(true);
        isLoading = true;
        loadSceneButton.interactable = false;

        await LoadSceneASync();

        await fadeController.FadeIn();

        isLoading = false;
        //loadSceneButton.interactable = true;
        //gameObject.SetActive(false);
    }

    private async UniTask LoadSceneASync()
    {
        var progress = Progress.Create<float>(p=>
        {
            progressSlide.value = p;
            progressText.text = $"로딩중 ....{(int)(p * 100)}%";
        });

        var asyncOp = SceneManager.LoadSceneAsync(targetSceneName);
        asyncOp.allowSceneActivation = false;

        float startTime = Time.time;

        while(asyncOp.progress < 0.9f)
        {
            progress.Report(Mathf.Clamp01(asyncOp.progress / 0.9f));
            await UniTask.Yield();
        }

        float elapsed = Time.time - startTime;
        if(elapsed < minimumLoadTime)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(minimumLoadTime - elapsed));
        }

        progress.Report(1.0f);
        asyncOp.allowSceneActivation = true;
        await asyncOp.ToUniTask();
    }

}
