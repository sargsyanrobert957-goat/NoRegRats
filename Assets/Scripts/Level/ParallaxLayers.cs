using System;
using UnityEngine;

namespace NoRegRats
{
    /// <summary>
    /// Drawings behind a part of the level that drift with the camera (the subway station's wall,
    /// graffiti, train and arches). Each layer is placed in the scene as it should look with the
    /// camera at `referenceX`; it moves `parallax` of the camera's sideways movement from there, so
    /// higher numbers look further away. Measured from a fixed point, so a respawn anywhere puts them
    /// in the same place.
    /// </summary>
    public class ParallaxLayers : MonoBehaviour
    {
        [Serializable]
        public struct Layer
        {
            public Transform transform;
            [Range(0f, 1f)] public float parallax;
        }

        [SerializeField] Layer[] layers;
        [Tooltip("Camera x at which the layers are where they were placed.")]
        [SerializeField] float referenceX = 92f;
        [SerializeField] Transform cameraTransform;

        float[] baseX;

        void Start()
        {
            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;
            baseX = new float[layers.Length];
            for (int i = 0; i < layers.Length; i++)
                baseX[i] = layers[i].transform != null ? layers[i].transform.position.x : 0f;
        }

        void LateUpdate()
        {
            if (cameraTransform == null)
                return;
            float moved = cameraTransform.position.x - referenceX;
            for (int i = 0; i < layers.Length; i++)
            {
                Transform layer = layers[i].transform;
                if (layer == null)
                    continue;
                Vector3 p = layer.position;
                p.x = baseX[i] + moved * layers[i].parallax;
                layer.position = p;
            }
        }
    }
}
