using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SC_PersistentLoop : MonoBehaviour
{
    private static SC_PersistentLoop Instance;

    private AudioSource _audioSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        _audioSource = GetComponent<AudioSource>();
        _audioSource.Play();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}