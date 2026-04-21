using UnityEngine;

public class EnemyDeathSound : MonoBehaviour
{
    [SerializeField] private AudioClip deathSFX;
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    private void OnEnable()
    {
        EnemyHealth.OnEnemyKilled += PlayDeathSound;
    }

    private void OnDisable()
    {
        EnemyHealth.OnEnemyKilled -= PlayDeathSound;
    }

    private void PlayDeathSound(Enemy enemy)
    {
        // Only play the sound for THIS enemy, not all enemies
        if (enemy.gameObject == gameObject)
        {
            audioSource.PlayOneShot(deathSFX);
        }
    }
}
