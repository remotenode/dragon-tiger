using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

namespace Playmex.Audio
{
    public class VolumeHandler : MonoBehaviour, IChangeVolume
    {
        [SerializeField] private string _key = "default";

        [Space(10)]
        [SerializeField] AudioMixer _masterMixer;
        [SerializeField] private Slider _slider;

        public string key => _key;
        public Slider slider => _slider;

        public float Log10Volume(float volume) => Mathf.Log10(volume) * 20;
        public void ChangeVolume(float volume)
        {
            if (_masterMixer.SetFloat(_key, Log10Volume(volume)))
                PlayerPrefs.SetFloat(_key, volume);
        }
        private void Awake()
        {
            if (!_slider)
                return;

            _slider.minValue = 0.0001f;
            _slider.maxValue = 1;

            _slider.onValueChanged.AddListener(ChangeVolume);
        }
        private void Start()
        {
            _slider.value = PlayerPrefs.GetFloat(_key, 1);
        }
        private void OnDestroy()
        {
            if (!_slider)
                return;

            _slider.onValueChanged.RemoveListener(ChangeVolume);
        }
    }
}