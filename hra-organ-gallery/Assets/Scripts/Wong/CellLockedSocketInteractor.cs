using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace HRAOrganGallery
{
    [DisallowMultipleComponent]
    public class CellLockedSocketInteractor : XRSocketInteractor
    {
        private CellId myId;

        protected override void Awake()
        {
            base.Awake();
            myId = GetComponent<CellId>();
            if (myId == null)
                myId = gameObject.AddComponent<CellId>(); // ensure socket has an ID  
        }

        private bool Matches(IXRInteractable interactable)
        {
            var comp = interactable as Component;
            if (comp == null || myId == null) return false;

            var otherId = comp.GetComponent<CellId>();
            return otherId != null && otherId.Id == myId.Id;
        }

        public override bool CanHover(IXRHoverInteractable interactable)
        {
            return base.CanHover(interactable) && Matches(interactable);
        }

        public override bool CanSelect(IXRSelectInteractable interactable)
        {
            return base.CanSelect(interactable) && Matches(interactable);
        }
    }
}
