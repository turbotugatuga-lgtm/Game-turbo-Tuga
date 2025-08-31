using UnityEngine;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    static Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
    static AudioSource source;

    void Awake()
    {
        if (source == null)
        {
            GameObject go = new GameObject("AudioOneShots");
            source = go.AddComponent<AudioSource>();
            DontDestroyOnLoad(go);
        }
    }

    public static void Register(string key, AudioClip clip)
    {
        if (!clips.ContainsKey(key)) clips.Add(key, clip);
    }

    public static void PlayOneShot(string key)
    {
        if (clips.TryGetValue(key, out var c)) source.PlayOneShot(c);
    }
}
