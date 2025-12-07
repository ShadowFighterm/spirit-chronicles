using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

public class VolumeManager : MonoBehaviour
{
    public static VolumeManager Instance { get; private set; }
    private Coroutine segmentCoroutine;
    public float volumeLevel = 1f;
    private float maxMusicVolume = 0.2f;
    [Header("Audio Sources")]
    private AudioSource musicSource;
    public AudioSource playerSfxSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        musicSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if(GameManager.Instance.isGameRunning)
            maxMusicVolume = 0.2f;
        else
            maxMusicVolume = 1f;
        UpdateVolume();
    }   
    public void PlaySegment(AudioClip clip, float startTime, float endTime)
    {
        segmentCoroutine = StartCoroutine(SegmentLoop(startTime, endTime));
    }

    public void StopSegment()
    {
        if (segmentCoroutine != null)
        {
            StopCoroutine(segmentCoroutine);
            segmentCoroutine = null;
        }
        musicSource.Stop();
    }
    IEnumerator SegmentLoop(float startTime, float endTime)
    {
        musicSource.time = startTime;
        musicSource.Play();
        while(true)
        {
            if(musicSource.time >= endTime)
                musicSource.time = startTime;
        }
    }

    public void EnableSFX(bool enable)
    {
        playerSfxSource.mute = !enable;
    }

    public void EnableMusic(bool enable)
    {
        musicSource.mute = !enable;
    }

    public void UpdateVolume()
    {
        musicSource.volume = Mathf.Lerp(musicSource.volume, maxMusicVolume * volumeLevel, Time.deltaTime);
        playerSfxSource.volume = Mathf.Lerp(musicSource.volume, volumeLevel, Time.deltaTime);
    }

}
