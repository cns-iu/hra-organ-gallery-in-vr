using Assets.Scripts.Data;
using Assets.Scripts.Scene;
using HRAOrganGallery.Assets.Scripts.Scene;
using UnityEngine;

namespace HRAOrganGallery
{
    public class ShowSelectedOrgan : MonoBehaviour
    {
        [SerializeField] private Color32 _outlineColor = new Color32(255, 0, 67, 255);
        private void Awake()
        {
            OrganCaller.OnOrganPicked += ShowHide;
        }

        private void OnDestroy()
        {
            OrganCaller.OnOrganPicked -= ShowHide;
        }

        private void ShowHide(OrganData data)
        {
            SceneSetup.Instance.OrgansLowRes.ForEach(organ =>
            {
                //guarding clause: if a default organ, return
                if (SceneConfiguration.Instance.DefaultOrgansToShow.Contains(organ.GetComponent<OrganData>().RepresentationOf)) return;

                //set currently selected organ active in low res version
                organ.SetActive(data.ReferenceOrgan == organ.GetComponent<OrganData>().ReferenceOrgan);

                if (organ.activeSelf)
                {
                    if (organ.TryGetComponent<Outline>(out Outline o))
                    {
                        o.OutlineColor = _outlineColor;
                    }
                    else
                    {
                        Outline newoOutline = organ.AddComponent<Outline>();
                        newoOutline.OutlineColor = _outlineColor;
                    }
                    

                }
                else
                {
                    Destroy(organ.GetComponent<Outline>());
                }
            });
        }
    }
}
