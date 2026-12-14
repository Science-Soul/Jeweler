using System.Collections;
using UnityEngine;
using YG; // Пространство имен PluginYG 2.0

[RequireComponent(typeof(AudioSource))]
public class MusicBackgroundManager : MonoBehaviour
{
    public static MusicBackgroundManager Instance { get; private set; }

    [Header("Настройки плейлиста")]
    [SerializeField] private AudioClip[] _playlist;
    [SerializeField] private float _delayBetweenTracks = 10.0f; // Пауза в секундах между треками
    [SerializeField] private bool _shuffle = false; // Играть в случайном порядке?

    private AudioSource _audioSource;
    private int _currentTrackIndex = 0;
    private bool _isMusicStarted = false;
    private bool _isAdActive = false;
    private bool _isAppPaused = false;
    private bool _isManuallyPaused = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        _audioSource = GetComponent<AudioSource>();
        _audioSource.playOnAwake = false;
        _audioSource.loop = false;
    }

    private void OnEnable()
    {
        // Подписываемся на открытие и закрытие любой рекламы (Interstitial и Rewarded)
        YG2.onOpenAnyAdv += OnAdOpen;
        YG2.onCloseAnyAdv += OnAdClose;
    }

    private void OnDisable()
    {
        // Обязательно отписываемся при уничтожении объекта
        YG2.onOpenAnyAdv -= OnAdOpen;
        YG2.onCloseAnyAdv -= OnAdClose;
    }

    private void Update()
    {
        // Запуск плейлиста по первому касанию/клику (требование браузеров)
        if (!_isMusicStarted && (Input.touchCount > 0 || Input.GetMouseButtonDown(0)))
        {
            if (_playlist != null && _playlist.Length > 0)
            {
                _isMusicStarted = true;
                StartCoroutine(PlayPlaylistRoutine());
            }
        }
    }

    private IEnumerator PlayPlaylistRoutine()
    {
        if (_shuffle && _playlist.Length > 1)
        {
            _currentTrackIndex = Random.Range(0, _playlist.Length);
        }

        while (true)
        {
            AudioClip clip = _playlist[_currentTrackIndex];
            _audioSource.clip = clip;
            _audioSource.Play();

            // Если реклама или сворачивание случились в момент старта трека, сразу ставим на паузу
            if (_isAppPaused || _isAdActive)
            {
                UpdateAudioState();
            }

            // Ждем окончания трека с учетом всех флагов паузы
            while (_audioSource.isPlaying || _isManuallyPaused || _isAppPaused || _isAdActive)
            {
                yield return null;
            }

            // Пауза между треками
            float timer = 0f;
            while (timer < _delayBetweenTracks)
            {
                if (!_isAppPaused && !_isAdActive && !_isManuallyPaused)
                {
                    timer += Time.unscaledDeltaTime;
                }
                yield return null;
            }

            // Выбираем следующий трек
            if (_shuffle && _playlist.Length > 1)
            {
                int nextIndex;
                do
                {
                    nextIndex = Random.Range(0, _playlist.Length);
                } while (nextIndex == _currentTrackIndex);

                _currentTrackIndex = nextIndex;
            }
            else
            {
                _currentTrackIndex = (_currentTrackIndex + 1) % _playlist.Length;
            }
        }
    }

    private void OnAdOpen()
    {
        _isAdActive = true;
        UpdateAudioState();
    }

    private void OnAdClose()
    {
        _isAdActive = false;
        UpdateAudioState();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        _isAppPaused = pauseStatus;
        UpdateAudioState();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        _isAppPaused = !hasFocus;
        UpdateAudioState();
    }

    private void UpdateAudioState()
    {
        bool shouldPause = _isAppPaused || _isAdActive;

        // Ставим на паузу конкретный AudioSource, а не только глобальный AudioListener
        if (shouldPause && !_isManuallyPaused)
        {
            if (_audioSource.isPlaying)
            {
                _audioSource.Pause();
            }
            _isManuallyPaused = true;
        }
        else if (!shouldPause && _isManuallyPaused)
        {
            _isManuallyPaused = false;
            _audioSource.UnPause();
        }
    }
}
