using UnityEngine;

// Ses efektlerini çalan küçük yardımcı sınıf.
// Sesler Assets/Resources/Sounds klasöründe durur, adıyla çağrılır: Sfx.Play("jump");
public static class Sfx
{
    public static void Play(string name, float volume = 1f)
    {
        AudioClip clip = Resources.Load<AudioClip>("Sounds/" + name);
        if (clip == null) return;

        AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, volume);
    }

    // Sahne değişse bile çalmaya devam eden ses (örneğin game over)
    public static void PlayPersistent(string name, float volume = 1f)
    {
        AudioClip clip = Resources.Load<AudioClip>("Sounds/" + name);
        if (clip == null) return;

        GameObject go = new GameObject("Sfx_" + name);
        Object.DontDestroyOnLoad(go);

        AudioSource source = go.AddComponent<AudioSource>();
        source.clip = clip;
        source.volume = volume;
        source.Play();

        Object.Destroy(go, clip.length + 0.5f);
    }
}
