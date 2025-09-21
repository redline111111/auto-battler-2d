using UnityEngine;

public class BattleBootstrap : MonoBehaviour
{
    [Header("Prefabs")]
    public Combatant playerPrefab;
    public Combatant enemyPrefab;

    [Header("Spawn Points")]
    public Transform playerSpawn;
    public Transform enemySpawn;

    [Header("Managers")]
    public TurnManager turnManager;

    void Start()
    {
        if (Camera.main == null)
            Debug.LogWarning("[Bootstrap] Нет камеры с тегом MainCamera — установи тег на камеру!");

        var p = Instantiate(playerPrefab, playerSpawn.position, Quaternion.identity);
        p.Team = Team.Player; p.name = "Player";

        var e = Instantiate(enemyPrefab, enemySpawn.position, Quaternion.identity);
        e.Team = Team.Enemy; e.name = "Thief";

        if (turnManager == null)
        {
            #if UNITY_6000_0_OR_NEWER || UNITY_2023_1_OR_NEWER
                        turnManager = Object.FindFirstObjectByType<TurnManager>();
            #else
                        turnManager = Object.FindObjectOfType<TurnManager>();
            #endif
                        Debug.Log($"[Bootstrap] turnManager resolve: {(turnManager ? "OK" : "NULL")}");
        }

        if (turnManager == null)
        {
            Debug.LogError("[Bootstrap] TurnManager не найден в сцене!");
            return;
        }

        turnManager.player = p;
        turnManager.enemy  = e;

        Debug.Log($"[Bootstrap] Spawned Player@{playerSpawn.position} | Enemy@{enemySpawn.position}");
    }
}
