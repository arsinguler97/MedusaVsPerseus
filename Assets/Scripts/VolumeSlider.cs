using UnityEngine;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
    [SerializeField] private Slider slider;

    private void Start()
    {
        float savedVolume = PlayerPrefs.GetFloat("MasterVolumeValue", 1f);
        slider.value = savedVolume;

        AudioManager.Instance.SetMasterVolume(savedVolume);

        slider.onValueChanged.AddListener((v) =>
        {
            AudioManager.Instance.SetMasterVolume(v);
            PlayerPrefs.SetFloat("MasterVolumeValue", v);
        });
    }
}