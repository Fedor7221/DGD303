using UnityEngine;

public static class Sfx
{
    public static void Play(string name, float volume = 1f)
    {
        AudioClip clip = Resources.Load<AudioClip>("Sounds/" + name);
        AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, volume);
    }

    public static void PlayPersistent(string name)
    {
        AudioClip clip = Resources.Load<AudioClip>("Sounds/" + name);

        GameObject go = new GameObject("Sfx_" + name);
        Object.DontDestroyOnLoad(go);

        AudioSource source = go.AddComponent<AudioSource>();
        source.clip = clip;
        source.Play();

        Object.Destroy(go, clip.length + 0.5f);
    }
}
