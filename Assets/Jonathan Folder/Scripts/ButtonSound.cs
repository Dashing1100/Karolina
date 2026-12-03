using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(AudioSource))]
public class ButtonSound : MonoBehaviour
{
    [System.Serializable]
    public struct SoundEntry
    {
        public string key;
        public SoundProfile profile;
    }

    [SerializeField] private List<SoundEntry> sounds = new List<SoundEntry>();

    private AudioSource _source;
    private Dictionary<string, SoundProfile> _soundMap;

    private void Awake()
    {
        _source = GetComponent<AudioSource>();
        _source.playOnAwake = false;
        _source.spatialBlend = 0f; // Force 2D audio

        _soundMap = new Dictionary<string, SoundProfile>();
        foreach (var entry in sounds)
        {
            if (!string.IsNullOrEmpty(entry.key) && entry.profile != null)
            {
                _soundMap[entry.key] = entry.profile;
            }
        }
    }

    public void Play(string soundKey)
    {
        if (!_soundMap.TryGetValue(soundKey, out SoundProfile profile) || profile.clips.Length == 0)
        {
            Debug.LogWarning($"Sound key '{soundKey}' not found or has no clips on {gameObject.name}.");
            return;
        }

        // Pick a random clip from the array
        AudioClip clip = profile.clips[Random.Range(0, profile.clips.Length)];

        // Apply randomized volume and pitch
        float finalVolume = Mathf.Clamp01(profile.volume + Random.Range(-profile.volumeVariance, profile.volumeVariance));
        float finalPitch = Mathf.Clamp(profile.pitch + Random.Range(-profile.pitchVariance, profile.pitchVariance), 0.1f, 3f);

        _source.pitch = finalPitch;

        if (profile.loop)
        {
            _source.clip = clip;
            _source.volume = finalVolume;
            _source.loop = true;
            _source.Play();
        }
        else
        {
            // PlayOneShot allows overlapping sound effects on the same GameObject
            _source.PlayOneShot(clip, finalVolume);
        }
    }

    public void Stop()
    {
        _source.Stop();
    }
}
