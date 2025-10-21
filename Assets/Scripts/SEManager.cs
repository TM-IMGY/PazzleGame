using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SEManager : MonoBehaviour
{
    public static SEManager Instance;

    [SerializeField] AudioClip buttonClickClip;
    [SerializeField] AudioClip errorClip;
    [SerializeField] AudioClip dropClip;
    [SerializeField] AudioClip mergeClip;

    [SerializeField] AudioSource audioSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            audioSource = GetComponent<AudioSource>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlaySE(AudioClip clip)
    {
        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    public void PlayButtonClick() => PlaySE(buttonClickClip);
    public void PlayError() => PlaySE(errorClip);
    public void PlayDrop() => PlaySE(dropClip);
    public void PlayMerge() => PlaySE(mergeClip);
}
