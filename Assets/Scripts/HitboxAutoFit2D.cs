// Assets/Scripts/HitboxRect2D.cs
using UnityEngine;

[ExecuteAlways]
[DisallowMultipleComponent]
[RequireComponent(typeof(Combatant))]
public class HitboxRect2D : MonoBehaviour
{
    public enum CenterSource { RootPivot, RendererBounds, Transform }

    [Header("Size (local units)")]
    public Vector2 size = new Vector2(0.8f, 1.6f);
    public Vector2 padding = new Vector2(0.05f, 0.05f);

    [Header("Center source")]
    public CenterSource centerSource = CenterSource.RendererBounds;
    public SpriteRenderer referenceRenderer;   // назначь Body/Торс
    public Transform referenceTransform;       // или любой пустой "CenterAnchor"

    [Header("Options")]
    public bool isTrigger = true;

    [Header("Gizmo")]
    public bool drawGizmo = true;
    public Color gizmoColor = new Color(0f, 1f, 0f, 0.85f);

    BoxCollider2D _col;

    void EnsureCollider()
    {
        if (_col == null)
        {
            _col = GetComponent<BoxCollider2D>();
            if (_col == null) _col = gameObject.AddComponent<BoxCollider2D>();
        }
    }

    Vector2 ComputeCenterLocal()
    {
        switch (centerSource)
        {
            case CenterSource.RootPivot:
                return Vector2.zero; // центр в (0,0) корня
            case CenterSource.RendererBounds:
                if (referenceRenderer != null)
                {
                    var wc = referenceRenderer.bounds.center; // центр корпуса в мире
                    var lc = transform.InverseTransformPoint(wc); // → локальные координаты корня
                    return new Vector2(lc.x, lc.y);
                }
                return Vector2.zero;
            case CenterSource.Transform:
                if (referenceTransform != null)
                {
                    var wc = referenceTransform.position;
                    var lc = transform.InverseTransformPoint(wc);
                    return new Vector2(lc.x, lc.y);
                }
                return Vector2.zero;
            default:
                return Vector2.zero;
        }
    }

    void Apply()
    {
        EnsureCollider();
        _col.isTrigger = isTrigger;

        // фиксированный размер + паддинг
        var w = Mathf.Abs(size.x) + Mathf.Abs(padding.x);
        var h = Mathf.Abs(size.y) + Mathf.Abs(padding.y);
        _col.size = new Vector2(w, h);

        // центр из выбранного источника
        _col.offset = ComputeCenterLocal();
    }

    void Reset()      { Apply(); }
    void OnEnable()   { Apply(); }
    void OnValidate() { Apply(); }

    void OnDrawGizmos()
    {
        if (!drawGizmo) return;
        EnsureCollider();

        Gizmos.color = gizmoColor;
        Gizmos.matrix = transform.localToWorldMatrix;
        // рамка хитбокса
        Gizmos.DrawWireCube(_col.offset, _col.size);
        // крестик в центре
        Vector3 c = (Vector3)_col.offset;
        float s = Mathf.Min(_col.size.x, _col.size.y) * 0.15f;
        Gizmos.DrawLine(c + Vector3.left * s,  c + Vector3.right * s);
        Gizmos.DrawLine(c + Vector3.up   * s,  c + Vector3.down  * s);
        Gizmos.matrix = Matrix4x4.identity;
    }
}
