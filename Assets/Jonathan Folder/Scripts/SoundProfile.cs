using UnityEngine;

public class SoundProfile : MonoBehaviour
{
    public AudioClip[] clips;

    [Range(0f, 1f)] public float volume = 1f;
    [Range(0f, 0.5f)] public float volumeVariance = 0.05f;

    [Range(0.1f, 3f)] public float pitch = 1f;
    [Range(0f, 0.5f)] public float pitchVariance = 0.1f;

    public bool loop = false;
}
