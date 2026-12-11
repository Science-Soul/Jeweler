using System.Collections;
using UnityEngine;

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
        _audioSource.loop = false; // Обязательно отключаем loop, чтобы отслеживать конец трека
    }

    private void Update()
    {
        // Запуск плейлиста по первому касанию/клику (требование мобильного Safari)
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

            // Ждем, пока трек доиграет. 
            // Пока игра на паузе (свернута или идет реклама), _audioSource.isPlaying == false,
            // но мы проверяем флаги паузы, чтобы корутина не переключила трек раньше времени.
            while (_audioSource.isPlaying || _isAppPaused || _isAdActive)
            {
                yield return null;
            }

            // Пауза между треками (WaitForSeconds автоматически ставится на паузу при сворачивании, 
            // но лучше отсчитывать таймер вручную с учетом рекламы)
            float timer = 0f;
            while (timer < _delayBetweenTracks)
            {
                if (!_isAppPaused && !_isAdActive)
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
                } while (nextIndex == _currentTrackIndex); // Чтобы один трек не играл дважды подряд

                _currentTrackIndex = nextIndex;
            }
            else
            {
                _currentTrackIndex = (_currentTrackIndex + 1) % _playlist.Length;
            }
        }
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
        AudioListener.pause = _isAppPaused || _isAdActive;
    }

    public void SetAdPause(bool isAdPlaying)
    {
        _isAdActive = isAdPlaying;
        UpdateAudioState();
    }
}

