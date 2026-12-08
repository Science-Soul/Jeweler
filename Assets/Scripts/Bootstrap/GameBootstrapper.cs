using UnityEngine;
using UnityEngine.SceneManagement;
using YG;

public class GameBootstrapper : MonoBehaviour
{
    [Header("Точные названия сцен из Build Settings")]
    [SerializeField] private string firstLevelSceneName = "level0";
    [SerializeField] private string mainMenuSceneName = "_MainMenu";

    private void OnEnable()
    {
        // Подписываемся на событие получения данных от SDK Яндекса
        YG2.onGetSDKData += OnSDKReady;
    }

    private void OnDisable()
    {
        YG2.onGetSDKData -= OnSDKReady;
    }

    private void Start()
    {
        // Если SDK успел загрузиться еще до вызова Start — запускаем сразу
        if (YG2.isSDKEnabled)
        {
            OnSDKReady();
        }
    }

    private void OnSDKReady()
    {
        if (YG2.saves.isFirstLevelCompleted)
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
        else
        {
            SceneManager.LoadScene(firstLevelSceneName);
        }
    }
}
