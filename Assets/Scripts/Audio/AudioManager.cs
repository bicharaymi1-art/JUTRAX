using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource ambientSource;
    [SerializeField] private int sfxPoolSize = 10;

    [Header("Sahel Ambience & SFX Clips (Optionnel - sinon son genere)")]
    [SerializeField] private AudioClip sahelWindAmbience;
    [SerializeField] private AudioClip gunshotClip;
    [SerializeField] private AudioClip reloadClip;
    [SerializeField] private AudioClip hitMarkerClip;
    [SerializeField] private AudioClip explosionClip;
    [SerializeField] private AudioClip healClip;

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

        EnsureFallbackClips();
        InitializePool();
        PlayAmbience();
    }

    private void EnsureFallbackClips()
    {
        if (gunshotClip == null)
            gunshotClip = CreateNoiseBurstClip("Fallback_Gunshot", 0.14f, 18f, 180f);

        if (reloadClip == null)
            reloadClip = CreateToneClip("Fallback_Reload", 0.25f, 520f, 780f);

        if (hitMarkerClip == null)
            hitMarkerClip = CreateToneClip("Fallback_Hit", 0.08f, 950f, 300f);

        if (explosionClip == null)
            explosionClip = CreateNoiseBurstClip("Fallback_Explosion", 0.65f, 5f, 75f);

        if (healClip == null)
            healClip = CreateToneClip("Fallback_Heal", 0.35f, 440f, 880f);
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
    public void PlayExplosion(Vector3 position) => PlayClipAtPosition(explosionClip, position, 1f);
    public void PlayHeal(Vector3 position) => PlayClipAtPosition(healClip, position, 0.8f);

    private AudioClip CreateNoiseBurstClip(string clipName, float duration, float decayRate, float lowPassHz)
    {
        int sampleRate = 22050;
        int samples = Mathf.CeilToInt(sampleRate * duration);
        float[] data = new float[samples];
        System.Random rng = new System.Random();

        float filtered = 0f;
        float alpha = Mathf.Clamp01(lowPassHz / sampleRate * 6.28f);

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float env = Mathf.Exp(-decayRate * t);
            float white = (float)(rng.NextDouble() * 2.0 - 1.0);
            filtered += alpha * (white - filtered);
            data[i] = Mathf.Clamp(filtered * env * 2.2f, -1f, 1f);
        }

        AudioClip clip = AudioClip.Create(clipName, samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    private AudioClip CreateToneClip(string clipName, float duration, float startFreq, float endFreq)
    {
        int sampleRate = 22050;
        int samples = Mathf.CeilToInt(sampleRate * duration);
        float[] data = new float[samples];
        float phase = 0f;

        for (int i = 0; i < samples; i++)
        {
            float progress = (float)i / samples;
            float freq = Mathf.Lerp(startFreq, endFreq, progress);
            float env = Mathf.Sin(progress * Mathf.PI);
            phase += 2f * Mathf.PI * freq / sampleRate;
            data[i] = Mathf.Sin(phase) * env * 0.5f;
        }

        AudioClip clip = AudioClip.Create(clipName, samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
