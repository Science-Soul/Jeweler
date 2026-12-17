using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicBackgroundManager : MonoBehaviour
{
    public static MusicBackgroundManager Instance { get; private set; }

    [Header("Настройки плейлиста")]
    [SerializeField] private AudioClip[] _playlist;
    [SerializeField] private float _delayBetweenTracks = 10.0f;
    [SerializeField] private bool _shuffle = false;

    private AudioSource _audioSource;
    private int _currentTrackIndex = 0;
    private bool _isMusicStarted = false;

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

    private void Update()
    {
        if (_isMusicStarted) return;

        bool isTapEnded = Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Ended;
        bool isClickEnded = Input.GetMouseButtonUp(0);

        if (isTapEnded || isClickEnded)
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
            if (clip == null)
            {
                SelectNextTrack();
                yield return null;
                continue;
            }

            _audioSource.clip = clip;
            _audioSource.Play();

            float trackElapsed = 0f;
            float trackDuration = clip.length;

            while (trackElapsed < trackDuration)
            {
                // Не считаем время, если игра и звук на паузе от плагина
                if (!AudioListener.pause && Time.timeScale > 0f)
                {
                    if (_audioSource.isPlaying && _audioSource.time > 0f && _audioSource.time < trackDuration - 0.5f)
                    {
                        trackElapsed = _audioSource.time;
                    }
                    else
                    {
                        trackElapsed += Time.deltaTime;
                    }
                }
                yield return null;
            }

            _audioSource.Stop();

            // Пауза между треками (WaitForSeconds сам ставится на паузу при timeScale = 0)
            yield return new WaitForSeconds(_delayBetweenTracks);

            SelectNextTrack();
        }
    }

    private void SelectNextTrack()
    {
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
