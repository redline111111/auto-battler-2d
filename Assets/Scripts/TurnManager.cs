using UnityEngine;
using System.Collections;

public enum BattleState { PlayerTurn, EnemyTurn, Victory, Defeat }

public class TurnManager : MonoBehaviour
{
    [Header("Links (set by Bootstrap)")]
    public Combatant player;
    public Combatant enemy;

    [Header("Debug flags")]
    [SerializeField] bool enableHoverDebug = false; // ← ВКЛ/ВЫКЛ наведения/подсветки
    [SerializeField] bool debugHoverLogs = false;   // логи при смене ховера
    [SerializeField] bool drawMouseGizmo = true;    // гизмо точки мыши в Scene

    public BattleState State { get; private set; } = BattleState.PlayerTurn;

    private Combatant _hovered;
    private Vector3 _lastMouseWorld;
    private Vector3 _lastMouseScreen;

    void Start()
    {
        if (player) player.OnDied += OnDied;
        if (enemy)  enemy.OnDied  += OnDied;

        if (Camera.main == null)
            Debug.LogError("[TurnManager] MainCamera не найдена! Поставь тег MainCamera на камеру.");

        SetState(BattleState.PlayerTurn);
    }

    void OnDied(Combatant c)
    {
        ClearHover();
        if (c.Team == Team.Enemy)       SetState(BattleState.Victory);
        else if (c.Team == Team.Player) SetState(BattleState.Defeat);
    }

    void SetState(BattleState s)
    {
        if (State != s) ClearHover();
        State = s;
        Debug.Log($"[TurnManager] State → {s}");
    }

    void ClearHover()
    {
        if (_hovered != null)
        {
            _hovered.SetHighlighted(false);
            _hovered = null;
        }
    }

    void Update()
    {
        if (Camera.main)
        {
            _lastMouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            _lastMouseWorld.z = 0f;
        }

        if (State != BattleState.PlayerTurn || player == null) return;

        // --- Наведение ТОЛЬКО если включён флаг ---
        if (enableHoverDebug)
        {
            if ((Input.mousePosition - _lastMouseScreen).sqrMagnitude > 1f)
            {
                _lastMouseScreen = Input.mousePosition;

                var underMouse = PickCombatantUnderMouse(Team.Enemy);
                if (underMouse != _hovered)
                {
                    if (_hovered != null) _hovered.SetHighlighted(false);
                    _hovered = underMouse;
                    if (_hovered != null)
                    {
                        _hovered.SetHighlighted(true);
                        if (debugHoverLogs) Debug.Log($"[TurnManager] Hover → {_hovered.name}");
                    }
                }
            }
        }
        else
        {
            // Флаг выключен — подсветки нет
            if (_hovered != null) ClearHover();
        }

        // --- КЛИК: цель берём всегда, независимо от флага наведения ---
        if (Input.GetMouseButtonDown(0))
        {
            // если ховер включён, можно использовать _hovered, иначе — ищем цель на лету
            var target = enableHoverDebug ? (_hovered ?? PickCombatantUnderMouse(Team.Enemy))
                                          : PickCombatantUnderMouse(Team.Enemy);

            Debug.Log($"[TurnManager] LMB | target={(target ? target.name : "null")} @ {_lastMouseWorld}");

            if (target != null && player.CanAttack())
            {
                DoAttack(player, target);
                player.MarkAttacked();

                if (State == BattleState.PlayerTurn)
                    StartCoroutine(EnemyTurn());
            }
            else if (target == null)
            {
                Debug.LogWarning("[TurnManager] Кликаешь мимо цели. Проверь Collider2D врага и позицию камеры.");
            }
        }
    }

    Combatant PickCombatantUnderMouse(Team team)
    {
        if (Camera.main == null) return null;

        Vector3 world = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        world.z = 0f;

        var hits = Physics2D.OverlapPointAll(world);
        foreach (var h in hits)
        {
            var c = h.GetComponentInParent<Combatant>();
            if (c != null && c.Team == team && c.CurrentHP > 0)
                return c;
        }

        var ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        var rhits = Physics2D.GetRayIntersectionAll(ray, Mathf.Infinity);
        foreach (var rh in rhits)
        {
            var c = rh.collider.GetComponentInParent<Combatant>();
            if (c != null && c.Team == team && c.CurrentHP > 0)
                return c;
        }
        return null;
    }

    IEnumerator EnemyTurn()
    {
        SetState(BattleState.EnemyTurn);
        yield return new WaitForSeconds(0.4f);

        if (enemy != null && enemy.CurrentHP > 0 && player.CurrentHP > 0 && enemy.CanAttack())
        {
            DoAttack(enemy, player);
            enemy.MarkAttacked();
        }

        if (State == BattleState.EnemyTurn && player.CurrentHP > 0 && enemy.CurrentHP > 0)
            SetState(BattleState.PlayerTurn);
    }

    void DoAttack(Combatant attacker, Combatant defender)
    {
        Debug.Log($"[TurnManager] {attacker.name} → {defender.name} for {attacker.Attack}");
        defender.TakeDamage(attacker.Attack);
    }

    void OnDrawGizmos()
    {
        if (!drawMouseGizmo) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(_lastMouseWorld, 0.12f);
    }
}
