using UnityEngine.UI;
using UnityEngine.Audio;

namespace Playmex.Audio
{
    public interface IChangeVolume
    {
        string key { get; }
        Slider slider { get; }
        void ChangeVolume(float volume);
        float Log10Volume(float volume);
    }
}
