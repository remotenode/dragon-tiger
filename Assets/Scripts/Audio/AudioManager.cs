using UnityEngine;
using UnityEngine.Audio;

namespace Playmex.Audio
{
    public class AudioManager : MonoBehaviour
    {
        [Space(10)]
        [SerializeField] private AudioSource _winSound;
        [SerializeField] private AudioSource _chipCollectSound;
        [SerializeField] private AudioSource _buttonClickSound;

        public void PlayWinSound()
        {
            _winSound.Play();
        }

        public void PlayChipCollectSound()
        {
            _chipCollectSound.Play();
        }

        public void PlayButtonClickSound()
        {
            _buttonClickSound.Play();
        }
    }
}
