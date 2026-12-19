using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System.Linq;
using System;

public class Level : MonoBehaviour
{
    [HideInInspector] public bool isUpgragePurchased = true;
    //protected int instrumentChargeCoefficientForUpgrade = 2;
    public GameObject gameOver;
    public const int MAX_TOTAL_COLLECTED_PIECES = Instrument.BASE_CHARGE * 5;
    [HideInInspector] public int currentTotalPiecesCollected;
    [SerializeField] int initialInstrumentCharge;
    public enum LevelType
    {
        PieceColor,
        ROW,
        COLUMN,
        RAINBOW,
        ANVIL1,
        ANVIL2,
        FLASH
    }

    public Grid grid;
    public HUD hud;

    public LevelType type;

    public LevelType Type
    {
        get
        {
            return type;
        }
    }

    protected int currentScoreOLD;
    public Dictionary<object, int> currentScoresByTypeDict;

    protected bool didWin;

    protected Dictionary<ColorPiece.ColorType, int> remainingScoresDict;
    protected Dictionary<ColorPiece.ColorType, int> remainingScoresDict0;
    [Serializable]
    public struct RemainingScores
    {
        public ColorPiece.ColorType color;
        public int remainingScore;
    };
    public RemainingScores[] remainingScores;

    private const int NUMBER_OF_INSTRUMENTS_TOTAL = 5;
    [SerializeField]
    [Range(0, NUMBER_OF_INSTRUMENTS_TOTAL)] int numberOfInstrumentsAwailable = 1;

    [HideInInspector]
    public GameObject[] instruments;

    public event Action<ColorPiece.ColorType, int> ScoreUpdate;
    protected void OnScoreUpdate(ColorPiece.ColorType color, int score)
    {
        ScoreUpdate?.Invoke(color, score);
    }

    protected void Awake()
    {
        isUpgragePurchased = true; // Убрать после прохождения Basic Launch
        GameEvents.OnSetupInstruments += GameEvents_OnSetupInstruments; // Передали массив инструментов через ивент

        remainingScoresDict = new();
        foreach (RemainingScores s in remainingScores)
        {
            if (!remainingScoresDict.ContainsKey(s.color))
            {
                remainingScoresDict.Add(s.color, s.remainingScore);
            }
        }

        remainingScoresDict0 = new(remainingScoresDict);
    }

    // Start is called before the first frame update
    public virtual void Start()
    {
        foreach (GameObject go in instruments)
        {
                go.SetActive(false);
        }

        gameOver.SetActive(false);
        currentTotalPiecesCollected = initialInstrumentCharge;
        hud.SetInstrumentBar();
        CheckAllInstrumentsCharge();
    }

    private void GameEvents_OnSetupInstruments(Instrument[] instruments)
    {
        var instrumentsGO = instruments.Select(x => x.gameObject).Take(numberOfInstrumentsAwailable).ToArray();
        this.instruments = instrumentsGO;
    }

    public void CheckAllInstrumentsCharge()
    {
        foreach (GameObject go in instruments)
        {
            if (currentTotalPiecesCollected < go.GetComponent<Instrument>().INSTRUMENT_CHARGE)
            {
                go.SetActive(false);
            }
            else
            {
                go.SetActive(true);
            }
        }
    }

    protected virtual void OnScoreUpdate<T>(T type, int score)
    {

    }

    public virtual void OnPieceCleared(GamePiece piece)
    {
        currentScoreOLD += piece.score;
        if (currentTotalPiecesCollected < MAX_TOTAL_COLLECTED_PIECES)
        {
            currentTotalPiecesCollected++;
            if (isUpgragePurchased) currentTotalPiecesCollected++; // Если улучшение куплено, делаем двойное начисление очков.

            foreach (GameObject go in instruments)
            {
                if (currentTotalPiecesCollected >= go.GetComponent<Instrument>().INSTRUMENT_CHARGE)
                {
                    go.SetActive(true);
                }
            }
        }

        hud.SetInstrumentBar();
    }

    public virtual void OnAnvilScoreAdd(AnvilPiece anvil)
    {

    }

    public virtual void OnAnvilScoreSubtract(AnvilPiece anvil)
    {

    }

    public int GetRemainingForColorType(ColorPiece.ColorType colorType)
    {
        if (remainingScoresDict.ContainsKey(colorType))
        {
            return remainingScoresDict[colorType];
        }
        return 0;
    }
}
