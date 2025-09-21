// DamagePopupSpawner.cs — ДОБАВЬ поле родителя и спавн как ребёнка
using UnityEngine;
using TMPro;

[RequireComponent(typeof(Combatant))]
public class DamagePopupSpawner : MonoBehaviour
{
    public Transform popupsParent;                 // перетащи сюда персонажа/его "UI"
    public Vector2 worldOffset = new Vector2(0f, 1.9f);
    public Color popupColor = new Color(1f, 0.25f, 0.25f, 1f);
    public string sortingLayer = "CharactersUI";
    public int sortingOrder = 10;

    Combatant _c;

    void Awake()
    {
        _c = GetComponent<Combatant>();
        _c.OnDamaged += OnDamaged;
    }
    void OnDestroy()
    {
        if (_c != null) _c.OnDamaged -= OnDamaged;
    }

    void OnDamaged(Combatant who, int dmg, int newHP)
    {
        var parent = popupsParent ? popupsParent : transform;

        var go = new GameObject("DamagePopup");
        go.transform.SetParent(parent, false);
        go.transform.localPosition = (Vector3)worldOffset;

        var tmp = go.AddComponent<TextMeshPro>();
        var popup = go.AddComponent<DamagePopup>();
        popup.Init(dmg, popupColor, sortingLayer, sortingOrder);
    }
}
