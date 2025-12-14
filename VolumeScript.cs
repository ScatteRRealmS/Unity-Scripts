using UnityEngine;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
    public Slider volumeSlider;
    public AudioSource audioSource;

    void Start()
    {
        // Set slider to current volume
        if (volumeSlider != null && audioSource != null)
            volumeSlider.value = audioSource.volume;

        // Add listener to update volume when slider changes
        volumeSlider.onValueChanged.AddListener(SetVolume);
    }

    void SetVolume(float volume)
    {
        if (audioSource != null)
            audioSource.volume = volume;
    }
}