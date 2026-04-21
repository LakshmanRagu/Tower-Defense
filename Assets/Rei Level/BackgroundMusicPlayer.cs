using UnityEngine;

public class BackgroundMusicPlayer : MonoBehaviour
{
    [SerializeField] private AudioClip bgMusic;
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.loop = true;     // Background music should loop
        audioSource.playOnAwake = false;
    }

    private void Start()
    {
        if (bgMusic != null)
            audioSource.PlayOneShot(bgMusic);
    }
}
