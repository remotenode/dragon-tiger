using UnityEngine;

namespace JV.Utils
{
    public interface ITranslation
    {
        void Translate(Vector3 position);
        void LocalTranslate(Vector3 position);
    }
}