using UnityEngine;
using System;
using System.Collections.Generic;
public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    public AudioSource musicSource;
    public AudioSource playerSfxSource;
    public Dictionary<string, AudioClip> audioClips = new Dictionary<string, AudioClip>();
    public List<string> musicQueue = new List<string>();

    public Action onMusicEnded;
    public int queueIndex = 0;
    public bool isPlayingQueue = false;

    public void StopAllSound()
    {
        AudioSource[] audioSources = GetComponents<AudioSource>();
        foreach (AudioSource audioSource in audioSources)
        {
            audioSource.Stop();
        }
    }
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        LoadClips();
        onMusicEnded += AutoChangeMusic;
    }
    void LoadClips()
    {
        AudioClip[] clips = Resources.LoadAll<AudioClip>("Audio");
        for (int i = 0; i < clips.Length; i++)
        {
            audioClips.Add(clips[i].name, clips[i]);
        }
    }

    public void PlayMusic(string src="", float volumn=1)
    {
        if (src.Equals(""))
        {
            return;
        }
        musicSource.PlayOneShot(audioClips[src], volumn);
    }
    public void PlaySFXAt(string src="", float volumn=1f, Vector2 position=default)
    {
        if (src.Equals(""))
        {
            return;
        }
        AudioSource.PlayClipAtPoint(audioClips[src], position, volumn);
    }
    public void PlaySFXsAt(string[] src, float volumn=1f, Vector2 position=default)
    {
        if (src.Equals(""))
        {
            return;
        }
        AudioSource.PlayClipAtPoint(audioClips[src[UnityEngine.Random.Range(0, src.Length)]], position, volumn);
    }
    public void PlaySFX(string src="", float volumn = 1f)
    {
        if (src.Equals(""))
        {
            return;
        }
        playerSfxSource.PlayOneShot(audioClips[src], volumn);
    }
    public void PlaySFXs(string[] src=null, float volumn=1f)
    {
        if (src == null)
        {
            return;
        }
        playerSfxSource.PlayOneShot(audioClips[src[UnityEngine.Random.Range(0, src.Length)]], volumn);
    }
    public void PlayQueue()
    {
        isPlayingQueue = true;
        PlayIndex(0);
    }
    public void PlayIndex(int index)
    {
        if (index >= musicQueue.Count)
        {
            index = 0;
        }
        PlayMusic(musicQueue[index]);
    }
    void AutoChangeMusic()
    {
        if (!isPlayingQueue)
        {
            return;
        }

        queueIndex++;
        if(queueIndex >= musicQueue.Count)
        {
            queueIndex = 0;
        }
        PlayIndex(queueIndex);
    }

    public void CreateAudioSource(string loopSrc="", float volumn=1f)
    {
        AudioSource audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = audioClips[loopSrc];
        audioSource.volume = volumn;
        audioSource.loop = true;
        audioSource.Play();
    }

    void Update()
    {
        if(isPlayingQueue)
        {
            if(!musicSource.isPlaying)
            {
                onMusicEnded?.Invoke();
            }
        }
    }
}
