using System;
using UnityEngine;

namespace CoreLib.Submodule.UserInterface
{
    [RequireComponent(typeof(PugText))]
    [ExecuteInEditMode]
    public class PugTextGizmos : MonoBehaviour
    {
        private PugText text;

        private void Awake()
        {
            text = GetComponent<PugText>();
        }

        private void OnDrawGizmos()
        {
            Vector3 center = text.transform.position;
            float height = text.dimensions.height == 0 ? 1 : text.dimensions.height;
            Vector3 size = new Vector3(text.maxWidth, height, 0.1f);

            if (text.style.horizontalAlignment == PugTextStyle.HorizontalAlignment.left)
            {
                center.x += text.maxWidth / 2f;
            }else if (text.style.horizontalAlignment == PugTextStyle.HorizontalAlignment.right)
            {
                center.x -= text.maxWidth / 2f;
            }
            
            Gizmos.DrawWireCube(center, size);
        }
    }
}