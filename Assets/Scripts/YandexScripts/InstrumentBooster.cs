using UnityEngine;
using UnityEngine.UI;
using YG;

public class InstrumentBooster : MonoBehaviour
{
    private Level level;
    private string levelTag = "Level";
    private Button button;

    private void Awake()
    {
        level = GameObject.FindWithTag(levelTag).GetComponent<Level>();
        button = GetComponent<Button>();
    }

    // Повесьте этот метод на кнопку "Получить Молот за рекламу"
    public void WatchAdForInstrumentBoost()
    {
        // Останавливаем геймплей перед открытием рекламы (требование Яндекса)
        YG2.GameplayStop();

        // Первый параметр — любой текстовый ID для внутренней работы плагина
        // Второй параметр — код, который выполнится ТОЛЬКО если игрок досмотрел рекламу
        YG2.RewardedAdvShow("instrument_boost", () =>
        {
            BoostInstrumentCharge();
        });
    }

    private void BoostInstrumentCharge()
    {
        Debug.Log("Реклама просмотрена! Ускоряем накопление заряда.");

        // 1. Ваша логика добавления заряда инструмента или применения способности
        level.isUpgragePurchased = true;
        button.interactable = false;

        // 2. Сохраняем прогресс, если бустеры сохраняются в облаке
        // YG2.SaveProgress();

        // 3. Возобновляем геймплей
        YG2.GameplayStart();
        gameObject.SetActive(false);
    }
}
