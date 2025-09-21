using UnityEngine;
using System;

public enum Team { Player, Enemy }

[RequireComponent(typeof(Collider2D))]
public class Combatant : MonoBehaviour
{
    [Header("Team & Stats")]
    public Team Team = Team.Player;
    public int MaxHP = 30;
    public int Attack = 10;
    public float AttackCooldown = 0.5f;

    [Header("Visuals")]
    [SerializeField] private SpriteRenderer[] spriteRenderers;
    [SerializeField] private Color highlightColor = new Color(1f, 0.92f, 0.4f, 1f);

    public int CurrentHP { get; private set; }

    public event Action<Combatant,int,int> OnDamaged; // (who, dmg, newHP)
    public event Action<Combatant> OnDied;

    float _lastAttackTime = -999f;
    Color[] _baseColors;

    [Header("Hierarchy Roots")]
    public Transform graphicsRoot;
    public Transform uiRoot;

    void Awake()
    {
        CurrentHP = MaxHP;

        var col = GetComponent<Collider2D>();
        if (col == null) col = gameObject.AddComponent<BoxCollider2D>();
        col.isTrigger = true;

        if (graphicsRoot == null) graphicsRoot = transform.Find("Graphics");
        if (uiRoot == null) uiRoot = transform.Find("UI");

        if (spriteRenderers == null || spriteRenderers.Length == 0)
        {
            SpriteRenderer[] all = graphicsRoot
                ? graphicsRoot.GetComponentsInChildren<SpriteRenderer>(true)
                : GetComponentsInChildren<SpriteRenderer>(true);

            if (uiRoot != null)
                all = Array.FindAll(all, r => !r.transform.IsChildOf(uiRoot));

            spriteRenderers = all;
        }

        _baseColors = new Color[spriteRenderers.Length];
        for (int i = 0; i < spriteRenderers.Length; i++)
            _baseColors[i] = spriteRenderers[i].color;
    }

    public bool CanAttack() => Time.time - _lastAttackTime >= AttackCooldown && CurrentHP > 0;
    public void MarkAttacked() => _lastAttackTime = Time.time;

    public void TakeDamage(int amount)
    {
        if (CurrentHP <= 0) return;
        CurrentHP = Mathf.Max(0, CurrentHP - amount);
        OnDamaged?.Invoke(this, amount, CurrentHP);

        if (CurrentHP == 0)
        {
            OnDied?.Invoke(this);
            gameObject.SetActive(false);
        }
    }

    public void SetHighlighted(bool on)
    {
        if (spriteRenderers == null) return;
        for (int i = 0; i < spriteRenderers.Length; i++)
            spriteRenderers[i].color = on ? highlightColor : _baseColors[i];
    }
}
