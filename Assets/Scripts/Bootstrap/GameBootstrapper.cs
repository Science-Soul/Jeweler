using UnityEngine;
using UnityEngine.SceneManagement;
using CrazyGames;
using YG;

public class GameBootstrapper : MonoBehaviour
{
    [Header("Точные названия сцен из Build Settings")]
    [SerializeField] private string firstLevelSceneName = "level0";
    [SerializeField] private string mainMenuSceneName = "_MainMenu";

    private void Start()
    {
        // Принудительно включаем английский язык для компонентов LanguageYG на всех сценах
        YG2.SwitchLanguage("en");

        // Инициализируем официальный CrazyGames SDK
        CrazySDK.Init(() =>
        {
            OnSDKReady();
        });
    }

    private void OnSDKReady()
    {
        // Загружаем все сохранения из облака CrazyGames в статические поля GameSaves
        GameSaves.Load();

        if (GameSaves.isFirstLevelCompleted)
        {
            // Если попадаем в меню — геймплей еще не начат
            CrazySDK.Game.GameplayStop();
            SceneManager.LoadScene(mainMenuSceneName);
        }
        else
        {
            // Если сразу загружаем первый уровень — сообщаем платформе о старте геймплея
            CrazySDK.Game.GameplayStart();
            SceneManager.LoadScene(firstLevelSceneName);
        }
    }

}
