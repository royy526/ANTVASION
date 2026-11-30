using UnityEngine;
using UnityEngine.UI;

public class MusicSlider : MonoBehaviour
{
    [SerializeField] private Slider _musicSlider;

    void Start()
    {
        _musicSlider.value = 1f;
        _musicSlider.onValueChanged.AddListener(MusicManager.Instance.SetMusicVolume);
    }
}
