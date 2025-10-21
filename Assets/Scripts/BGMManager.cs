using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance;

    [SerializeField] List<AudioClip> homeClips;
    [SerializeField] List<AudioClip> playClips;

    [SerializeField] AudioSource bgmSource;
    [SerializeField] float crossfadeTime = 1.0f;

    Coroutine currentPlayRoutine;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayInitialBGM();
    }

    void PlayInitialBGM()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        if (currentScene.Contains("Home"))
        {
            PlayRandomBGM(homeClips);
        }
        else
        {
            PlayRandomBGM(playClips);
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (currentPlayRoutine != null)
        {
            StopCoroutine(currentPlayRoutine);
        }

        if (scene.name.Contains("Home"))
        {
            currentPlayRoutine = StartCoroutine(FadeAndPlay(homeClips));
        }
        else
        {
            currentPlayRoutine = StartCoroutine(FadeAndPlay(playClips));
        }
    }

    IEnumerator FadeAndPlay(List<AudioClip> clips)
    {
        // フェードアウト
        float time = 0f;
        float startVolume = bgmSource.volume;

        while (time < crossfadeTime)
        {
            bgmSource.volume = Mathf.Lerp(0, startVolume, time / crossfadeTime);
            time += Time.deltaTime;
            yield return null;
        }

        bgmSource.Stop();

        PlayRandomBGM(clips);

        // フェードイン
        time = 0f;
        while (time < crossfadeTime)
        {
            bgmSource.volume = Mathf.Lerp(0, startVolume, time / crossfadeTime);
            time += Time.deltaTime;
            yield return null;
        }

        bgmSource.volume = startVolume;
    }

    void PlayRandomBGM(List<AudioClip> clips)
    {
        if (clips.Count == 0) return;

        AudioClip selected = clips[Random.Range(0, clips.Count)];
        bgmSource.clip = selected;
        bgmSource.Play();
    }
}
