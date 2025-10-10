using UnityEngine;

namespace HRAOrganGallery
{
    [DisallowMultipleComponent]
    public class CellId : MonoBehaviour
    {
        [SerializeField] private string id;
        public string Id => id;

        public void Set(string value) => id = value;

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (string.IsNullOrEmpty(id))
                id = gameObject.name;
        }
#endif
    }
}
