using UnityEngine;
using UnityEngine.UI;

namespace ProjectAllTime.VN.Dialogue
{
    [DisallowMultipleComponent]
    public sealed class VNBacklogMatte : BaseMeshEffect
    {
        private static readonly Color32 Light = new(49, 53, 57, 255);
        private static readonly Color32 Middle = new(41, 47, 50, 255);
        private static readonly Color32 Dark = new(38, 45, 49, 255);

        public override void ModifyMesh(VertexHelper vertices)
        {
            if (!IsActive()) return;
            var rect = graphic.rectTransform.rect;
            var vertex = new UIVertex();
            for (var i = 0; i < vertices.currentVertCount; i++)
            {
                vertices.PopulateUIVertex(ref vertex, i);
                var horizontal = Mathf.InverseLerp(rect.xMin, rect.xMax, vertex.position.x);
                var vertical = Mathf.InverseLerp(rect.yMax, rect.yMin, vertex.position.y);
                var gradient = horizontal * .68f + vertical * .32f;
                vertex.color = gradient < .45f
                    ? Color32.Lerp(Light, Middle, gradient / .45f)
                    : Color32.Lerp(Middle, Dark, (gradient - .45f) / .55f);
                vertices.SetUIVertex(vertex, i);
            }
        }
    }
}
