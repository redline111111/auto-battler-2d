using UnityEngine;
using TMPro;

public class DamagePopup : MonoBehaviour
{
    public float life = 0.6f;
    public float riseSpeed = 1.2f;
    public Vector2 randomKick = new Vector2(0.3f, 0.1f);

    TMP_Text _txt;
    float _t;
    Vector3 _vel;

    public void Init(int damage, Color color, string sortingLayer, int sortingOrder)
    {
        if (_txt == null) _txt = GetComponent<TMP_Text>();
        _txt.text = "-" + damage.ToString();
        _txt.color = color;
        _txt.alignment = TextAlignmentOptions.Center;
        _txt.fontSize = 5f;

        var r = GetComponent<Renderer>();
        r.sortingLayerName = sortingLayer;
        r.sortingOrder = sortingOrder;

        _vel = new Vector3(Random.Range(-randomKick.x, randomKick.x), Random.Range(0.8f, 1.2f) + randomKick.y, 0f);
    }

    void Update()
    {
        _t += Time.deltaTime;
        transform.position += (_vel + Vector3.up * riseSpeed) * Time.deltaTime;

        float a = Mathf.Clamp01(1f - (_t / life));
        var c = _txt.color; c.a = a; _txt.color = c;

        if (_t >= life) Destroy(gameObject);
    }
}
