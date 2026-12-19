using System.Collections;
using CrazyGames;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using YG;

public class SceneFinisher : MonoBehaviour
{
    public GameObject sceneEnding;
    public GameObject progressPanel;
    public Slider progressBar;
    public TextMeshProUGUI progressText;

    public void LoadNextScene()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;

        if (SceneManager.GetActiveScene().name == "level0" && !GameSaves.isFirstLevelCompleted)
        {
            GameSaves.isFirstLevelCompleted = true;
            GameSaves.Save();
        }

        // По правилам CrazyGames не показываем рекламу после самого первого уровня (level0)
        // или если игрок еще ни разу не завершал первый уровень
        if (currentSceneName == "level0" || !GameSaves.isFirstLevelCompleted)
        {
            StartCoroutine(LoadAsyncScene());
            return;
        }

        // Останавливаем геймплей перед показом рекламы (требование CrazyGames)
        CrazySDK.Game.GameplayStop();

        // Показываем межстраничную рекламу, а после закрытия/ошибки грузим следующую сцену
        CrazySDK.Ad.RequestAd(CrazyAdType.Midgame,
            () =>
            {
                // Реклама началась: отключаем звук
                AudioListener.volume = 0f;
            },
            (error) =>
            {
                // Реклама не показалась (например, кулдаун): возвращаем звук и грузим сцену
                AudioListener.volume = 1f;
                StartCoroutine(LoadAsyncScene());
            },
            () =>
            {
                // Реклама завершилась: возвращаем звук и грузим сцену
                AudioListener.volume = 1f;
                StartCoroutine(LoadAsyncScene());
            }
        );
    }

    IEnumerator LoadAsyncScene()
    {
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;
        if (sceneIndex == SceneManager.sceneCountInBuildSettings - 1)
        {
            SceneManager.LoadScene(0);
            Debug.Log("Это была последняя сцена!");
            yield break;
        }

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneIndex + 1);
        int FirstExtraLevelSceneNumber = SceneUtility.GetBuildIndexByScenePath("Assets/Scenes/ExtraLevels/_ORDERED/1.1_StartExtraLevels.unity");

        if (sceneIndex >= GameSaves.highestUnlockedLevelIndex && sceneIndex < FirstExtraLevelSceneNumber - 1)
        {
            GameSaves.highestUnlockedLevelIndex = sceneIndex + 1;
            GameSaves.Save();
            // Лидерборд Яндекса удален, так как в CrazySDK стандартные лидерборды не используются
        }

        if (sceneIndex >= GameSaves.highestUnlockedExtraLevelIndexDelta + FirstExtraLevelSceneNumber - 1)
        {
            GameSaves.highestUnlockedExtraLevelIndexDelta = sceneIndex + 2 - FirstExtraLevelSceneNumber;
            GameSaves.Save();
        }

        operation.allowSceneActivation = false;
        bool isFadeStarted = false;

        sceneEnding.SetActive(true);
        CanvasGroup endingCanvasGroup = sceneEnding.GetComponent<CanvasGroup>();
        progressPanel.SetActive(true);
        CanvasGroup progressBarCanvasGroup = progressPanel.GetComponent<CanvasGroup>();

        endingCanvasGroup.alpha = 0;
        progressBarCanvasGroup.alpha = 0;

        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);

            if (progressBar != null)
            {
                progressBar.value = progress;
            }

            if (progressText != null)
            {
                if (YG2.lang == "ru")
                    progressText.text = $"Загрузка: {progress * 100f:F0}%";
                else
                    progressText.text = $"Loading: {progress * 100f:F0}%";
            }

            if (operation.progress >= 0.9f && !isFadeStarted)
            {
                isFadeStarted = true;
                progressBarCanvasGroup.DOFade(1, 2f).SetUpdate(true);
                endingCanvasGroup.DOFade(1, 2f).SetUpdate(true).OnComplete(() =>
                {
                    Debug.Log("Анимация завершена");
                    // Сообщаем платформе, что начинается следующий уровень
                    CrazySDK.Game.GameplayStart();
                    operation.allowSceneActivation = true;
                });
            }

            yield return null;
        }
    }
}
