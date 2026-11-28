using UnityEngine;

public class JutraxSoundEffects : MonoBehaviour
{
    public static JutraxSoundEffects Instance { get; private set; }

    [Header("Custom Audio Clips (Optionnel - sinon son genere automatiquement)")]
    [SerializeField] private AudioClip customShootClip;
    [SerializeField] private AudioClip customReloadClip;
    [SerializeField] private AudioClip customExplosionClip;
    [SerializeField] private AudioClip customHealClip;
    [SerializeField] private AudioClip customHitClip;

    [Header("Volume Settings")]
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.75f;

    private AudioSource sfxSource;
    private AudioClip proceduralShoot;
    private AudioClip proceduralReload;
    private AudioClip proceduralExplosion;
    private AudioClip proceduralHeal;
    private AudioClip proceduralHit;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 0f;

        GenerateProceduralClips();
    }

    private void GenerateProceduralClips()
    {
        proceduralShoot = CreateNoiseBurstClip("SFX_Shoot", 0.14f, 18f, 180f);
        proceduralReload = CreateToneClip("SFX_Reload", 0.25f, 520f, 780f);
        proceduralExplosion = CreateNoiseBurstClip("SFX_Explosion", 0.65f, 5f, 75f);
        proceduralHeal = CreateToneClip("SFX_Heal", 0.35f, 440f, 880f);
        proceduralHit = CreateToneClip("SFX_Hit", 0.08f, 950f, 300f);
    }

    public void PlayShoot(Vector3 position)
    {
        AudioClip clip = customShootClip != null ? customShootClip : proceduralShoot;
        if (clip == null) return;

        sfxSource.pitch = Random.Range(0.94f, 1.06f);
        sfxSource.PlayOneShot(clip, sfxVolume);
    }

    public void PlayReload()
    {
        AudioClip clip = customReloadClip != null ? customReloadClip : proceduralReload;
        if (clip == null) return;

        sfxSource.pitch = 1f;
        sfxSource.PlayOneShot(clip, sfxVolume * 0.8f);
    }

    public void PlayExplosion(Vector3 position)
    {
        AudioClip clip = customExplosionClip != null ? customExplosionClip : proceduralExplosion;
        if (clip == null) return;

        AudioSource.PlayClipAtPoint(clip, position, sfxVolume);
    }

    public void PlayHeal()
    {
        AudioClip clip = customHealClip != null ? customHealClip : proceduralHeal;
        if (clip == null) return;

        sfxSource.pitch = 1f;
        sfxSource.PlayOneShot(clip, sfxVolume * 0.8f);
    }

    public void PlayHitMarker()
    {
        AudioClip clip = customHitClip != null ? customHitClip : proceduralHit;
        if (clip == null) return;

        sfxSource.pitch = 1.1f;
        sfxSource.PlayOneShot(clip, sfxVolume * 0.7f);
    }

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
}
