using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    public AudioClip music;
    public float volume = 0.4f;

    void Start()
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.clip = music;
        source.volume = volume;
        source.loop = true;
        source.Play();
    }
}