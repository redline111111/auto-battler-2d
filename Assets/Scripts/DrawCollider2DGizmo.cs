// Assets/Scripts/DrawCollider2DGizmo.cs
using UnityEngine;

[ExecuteAlways]
public class DrawCollider2DGizmo : MonoBehaviour
{
    public Color color = new Color(0f, 1f, 0f, 0.75f);

    void OnDrawGizmos()
    {
        Gizmos.color = color;
        foreach (var col in GetComponentsInChildren<Collider2D>(true))
        {
            if (!col.enabled) continue;
            var t = col.transform;
            Gizmos.matrix = t.localToWorldMatrix;

            if (col is BoxCollider2D b)
            {
                Gizmos.DrawWireCube(b.offset, b.size);
            }
            else if (col is CircleCollider2D c)
            {
                Gizmos.DrawWireSphere(c.offset, c.radius);
            }
            else if (col is CapsuleCollider2D cap)
            {
                Gizmos.DrawWireCube(cap.offset, cap.size);
            }
        }
        Gizmos.matrix = Matrix4x4.identity;
    }
}
