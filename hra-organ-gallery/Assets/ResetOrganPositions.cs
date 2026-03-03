using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

namespace HRAOrganGallery
{
    public class ResetOrgans : MonoBehaviour
    {
        [SerializeField] private GameObject[] organs;   
        private UnityEngine.Vector3[] originalPositions;            // Store starting positions
        private UnityEngine.Vector3[] originalScales;            // Store starting scales
        private UnityEngine.Quaternion[] originalRotations;            // Store starting rotations
        void Start()
        {
            // Collect organ starting positions in an array.
            originalPositions = new UnityEngine.Vector3[organs.Length];
            // Collect organ starting scales in an array.
            originalScales = new UnityEngine.Vector3[organs.Length];
            // Collect organ starting rotations in an array.
            originalRotations = new UnityEngine.Quaternion[organs.Length];
            for (int i = 0; i < organs.Length; i++)
            {
                originalPositions[i] = organs[i].transform.position;
                originalScales[i] = organs[i].transform.localScale;
                originalRotations[i] = organs[i].transform.rotation;
            }
        }

        public void ResetOrganPositions()
        {
            // Go through each organ and reset to original position
            for (int i = 0; i < organs.Length; i++)
            {
                //Make positions match originals
                if (organs[i].transform.position != originalPositions[i])
                {
                    organs[i].transform.position = originalPositions[i];
                }
                //Make scales match originals
                if (organs[i].transform.localScale != originalScales[i])
                {
                    organs[i].transform.localScale = originalScales[i];
                }
                //Make rotations match originals
                if (organs[i].transform.rotation != originalRotations[i])
                {
                    organs[i].transform.rotation = originalRotations[i];
                }
            }
        }


    }
}
