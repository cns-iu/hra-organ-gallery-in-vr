using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HRAOrganGallery
{
    public interface ISizeChanger
    {
        void Increase();
        void Decrease();
        void SetDefault();
    }
}
