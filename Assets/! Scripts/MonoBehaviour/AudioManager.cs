using System;
using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [field: SerializeField]
    public AudioSource BackgroundMusic { get; private set; }
    [field: SerializeField]
    public AudioSource JumpSFX { get; private set; }
    [field: SerializeField]
    public AudioSource ScoreSFX { get; private set; }
    [field: SerializeField]
    public AudioSource GameOverSFX { get; private set; }
    [field: SerializeField]
    public AudioSource ButtonClickSFX { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    public static void WaitAndRun(AudioSource audioSource, Action callback)
    {
        Instance.StartCoroutine(WaitAndRunCoroutine(audioSource, callback));
    }

    private static IEnumerator WaitAndRunCoroutine(AudioSource audioSource, Action callback)
    {
        yield return new WaitForSecondsRealtime(audioSource.clip.length - audioSource.time);
        callback?.Invoke();
    }
}
