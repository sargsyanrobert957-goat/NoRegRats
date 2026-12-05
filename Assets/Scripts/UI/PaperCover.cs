using UnityEngine;
using UnityEngine.UI;

namespace NoRegRats
{
    /// <summary>
    /// A four-cornered patch of blank paper laid over part of its parent picture: the intro's comic
    /// pages use it to hide panels not shown yet (the dividers can slant, so it isn't a rectangle).
    /// Corners are 0 to 1 of the parent, from its top-left, clockwise from the top-left one.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public class PaperCover : MaskableGraphic
    {
        Vector2[] corners = { Vector2.zero, Vector2.right, Vector2.one, Vector2.up };

        public void SetCorners(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
        {
            corners = new[] { a, b, c, d };
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = rectTransform.rect;
            foreach (Vector2 p in corners)
                vh.AddVert(new Vector3(r.xMin + p.x * r.width, r.yMax - p.y * r.height), color, Vector4.zero);
            vh.AddTriangle(0, 1, 2);
            vh.AddTriangle(0, 2, 3);
        }
    }
}
