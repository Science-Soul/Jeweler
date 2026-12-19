using CrazyGames;
using UnityEngine;

public class InstrumentBooster : MonoBehaviour
{
    private Level level;
    private string levelTag = "Level";

    private void Awake()
    {
        level = GameObject.FindWithTag(levelTag).GetComponent<Level>();
    }

    // Повесьте этот метод на кнопку "Получить Молот за рекламу"
    public void WatchAdForInstrumentBoost()
    {
        // Останавливаем геймплей перед открытием рекламы (требование CrazyGames)
        CrazySDK.Game.GameplayStop();

        CrazySDK.Ad.RequestAd(CrazyAdType.Rewarded,
            () =>
            {
                // Реклама началась: отключаем звук игры
                AudioListener.volume = 0f;
            },
            (error) =>
            {
                // Ошибка или игрок закрыл рекламу раньше времени: возвращаем звук и возобновляем геймплей БЕЗ награды
                Debug.LogWarning($"Не удалось показать Rewarded-рекламу: {error}");
                AudioListener.volume = 1f;
                CrazySDK.Game.GameplayStart();
            },
            () =>
            {
                // Игрок полностью досмотрел рекламу: возвращаем звук и выдаем награду
                AudioListener.volume = 1f;
                BoostInstrumentCharge();
            }
        );
    }

    private void BoostInstrumentCharge()
    {
        Debug.Log("Реклама просмотрена! Ускоряем накопление заряда.");

        // 1. Ваша логика добавления заряда инструмента или применения способности
        level.isUpgragePurchased = true;

        // 2. Возобновляем геймплей
        CrazySDK.Game.GameplayStart();
        gameObject.SetActive(false);
    }
}

