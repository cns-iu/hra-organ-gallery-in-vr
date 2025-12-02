using UnityEngine;

namespace HRAOrganGallery
{
    public class CellTetherInitializer : MonoBehaviour
    {
        public Transform socketsParent;
        public Transform cellsParent;

        private void Start()
        {
            foreach (Transform socket in socketsParent)
            {
                var socketId = socket.GetComponent<CellId>();
                if (socketId == null) continue;

                // find matching cell
                foreach (Transform cell in cellsParent)
                {
                    var cellId = cell.GetComponent<CellId>();
                    if (cellId != null && cellId.Id == socketId.Id)
                    {
                        var tether = cell.GetComponent<CellTetherLine>();
                        if (tether != null)
                            tether.Initialize(socket);
                    }
                }
            }
        }
    }
}
