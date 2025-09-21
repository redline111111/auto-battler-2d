// Assets/Scripts/HPBarUI.cs
using UnityEngine;
using TMPro;

[ExecuteAlways]
public class HPBarUI : MonoBehaviour
{
    [Header("Target")]
    public Combatant target;
    public Vector2 worldOffset = new Vector2(0f, 1.6f); // позиция над головой

    [Header("Bar")]
    public float width = 1.2f;
    public float height = 0.18f;
    public Color backColor = new Color(0f, 0f, 0f, 0.65f);
    public Color fillColor = new Color(0.2f, 0.95f, 0.2f, 0.95f);
    public string sortingLayer = "CharactersUI";
    public int sortingOrder = 0;

    [Header("Name (TMP)")]
    public float nameOffsetY = 0.22f;
    public Color nameColor = Color.white;
    public float nameFontSize = 4f; // world-space шрифт (SDF)
    public bool alwaysShowNameForPlayer = false; // по ТЗ игроку — пусто

    SpriteRenderer _back, _fill;
    TMP_Text _name;
    string _lastShownName;
    static Sprite _pixel;
    

    void Reset()
    {
        target = GetComponentInParent<Combatant>();
        Setup();
    }

    void OnEnable()  { Setup(); }
    void OnValidate(){ Setup(); }

    void Setup()
    {
        if (target == null) target = GetComponentInParent<Combatant>();
        if (_pixel == null) _pixel = MakePixel();

        // контейнер
        transform.localScale = Vector3.one;

        // фон
        if (_back == null)
        {
            var go = GetOrCreate("HP_Back");
            _back = GetOrAdd<SpriteRenderer>(go);
        }
        _back.sprite = _pixel;
        _back.color = backColor;
        _back.sortingLayerName = sortingLayer;
        _back.sortingOrder = sortingOrder;

        // заполнение
        if (_fill == null)
        {
            var go = GetOrCreate("HP_Fill");
            _fill = GetOrAdd<SpriteRenderer>(go);
        }
        _fill.sprite = _pixel;
        _fill.color = fillColor;
        _fill.sortingLayerName = sortingLayer;
        _fill.sortingOrder = sortingOrder + 1;

        // имя
        if (_name == null)
        {
            var go = GetOrCreate("Name");
            var tmp = go.GetComponent<TMP_Text>();
            if (tmp == null) tmp = go.AddComponent<TextMeshPro>();
            _name = tmp;
        }
        _name.alignment = TextAlignmentOptions.Center;
        _name.color = nameColor;
        _name.fontSize = nameFontSize;
        _name.enableKerning = true;
        _name.enableWordWrapping = false;
        var mr = _name.GetComponent<Renderer>();
        mr.sortingLayerName = sortingLayer;
        mr.sortingOrder = sortingOrder + 2;

        UpdateName(force:true);
        UpdateImmediate();
    }

   void Update()
    {
        if (target == null) return;

        // позиция
        Vector3 worldPos = target.transform.position + (Vector3)worldOffset;
        transform.position = worldPos;

        UpdateImmediate();
        UpdateName(); // <- проверяем, не изменилось ли имя
    }

    void UpdateImmediate()
    {
        if (target == null) return;

        float pct = target.MaxHP > 0 ? Mathf.Clamp01((float)target.CurrentHP / target.MaxHP) : 0f;

        // фон — центрированный прямоугольник
        _back.transform.position = transform.position;
        _back.transform.localScale = new Vector3(width, height, 1f);

        // заливка — левый якорь
        // Хитрость: масштабируем по X и сдвигаем, чтобы левая кромка оставалась на месте
        Vector3 left = transform.position + Vector3.left * (width * 0.5f);
        float w = Mathf.Max(0.0001f, width * pct);
        _fill.transform.position = left + Vector3.right * (w * 0.5f);
        _fill.transform.localScale = new Vector3(w, height * 0.65f, 1f);

        // имя
        _name.transform.position = transform.position + Vector3.up * nameOffsetY;
    }

   void UpdateName(bool force = false)
    {
        if (_name == null || target == null) return;

        string display = "";
        if (!(target.Team == Team.Player && !alwaysShowNameForPlayer))
        {
            display = target.name;
            const string clone = "(Clone)";
            int idx = display.LastIndexOf(clone);
            if (idx >= 0) display = display.Remove(idx).TrimEnd();
        }

        if (force || _lastShownName != display)
        {
            _name.text = display;
            _lastShownName = display;
        }
    }

    static T GetOrAdd<T>(GameObject go) where T : Component
    {
        var c = go.GetComponent<T>();
        if (c == null) c = go.AddComponent<T>();
        return c;
    }

    GameObject GetOrCreate(string child)
    {
        var t = transform.Find(child);
        if (t) return t.gameObject;
        var go = new GameObject(child);
        go.transform.SetParent(transform, false);
        return go;
    }

    static Sprite MakePixel()
    {
        var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
    }
}
