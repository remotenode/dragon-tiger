using System.Collections.Generic;
using System.Collections;
using System;
using UnityEngine;

namespace Playmex.Cloth.Chips
{
    public interface IChipstackAnimation 
    {
        IEnumerator Play(Transform chipStackTransform, Action callback = null);
        void Move(Transform chipStackTransform, Action callback = null);
    }
}
