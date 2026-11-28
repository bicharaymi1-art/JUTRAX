using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource ambientSource;
    [SerializeField] private int sfxPoolSize = 10;

    [Header("Sahel Ambience & SFX Clips")]
    [SerializeField] private AudioClip sahelWindAmbience;
    [SerializeField] private AudioClip gunshotClip;
    [SerializeField] private AudioClip reloadClip;
    [SerializeField] private AudioClip hitMarkerClip;

    private AudioSource[] sfxPool;
    private int currentPoolIndex;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitializePool();
        PlayAmbience();
    }

    private void InitializePool()
    {
        sfxPoolSize = Mathf.Clamp(sfxPoolSize, 4, 24);
        sfxPool = new AudioSource[sfxPoolSize];

        for (int i = 0; i < sfxPoolSize; i++)
        {
            GameObject child = new GameObject("SFX_Channel_" + i);
            child.transform.SetParent(transform);
            AudioSource src = child.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.spatialBlend = 0.85f;
            sfxPool[i] = src;
        }
    }

    public void PlayAmbience()
    {
        if (ambientSource == null)
        {
            ambientSource = gameObject.AddComponent<AudioSource>();
            ambientSource.loop = true;
            ambientSource.volume = 0.25f;
        }

        if (sahelWindAmbience != null && !ambientSource.isPlaying)
        {
            ambientSource.clip = sahelWindAmbience;
            ambientSource.Play();
        }
    }

    public void PlayClipAtPosition(AudioClip clip, Vector3 position, float volume = 1f)
    {
        if (clip == null || sfxPool == null || sfxPool.Length == 0)
            return;

        AudioSource src = sfxPool[currentPoolIndex];
        currentPoolIndex = (currentPoolIndex + 1) % sfxPool.Length;

        src.transform.position = position;
        src.pitch = Random.Range(0.95f, 1.05f);
        src.PlayOneShot(clip, volume);
    }

    public void PlayGunshot(Vector3 position) => PlayClipAtPosition(gunshotClip, position, 0.9f);
    public void PlayReload(Vector3 position) => PlayClipAtPosition(reloadClip, position, 0.75f);
    public void PlayHitMarker(Vector3 position) => PlayClipAtPosition(hitMarkerClip, position, 1f);

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

}
