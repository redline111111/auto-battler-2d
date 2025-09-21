using UnityEngine;

public enum SpawnTeam { Player, Enemy }

[ExecuteAlways]
public class SpawnPoint : MonoBehaviour
{
    public SpawnTeam team = SpawnTeam.Player;
    public float gizmoRadius = 0.5f;
    public bool drawLabel = true;

    void OnDrawGizmos()
    {
        Color c = team == SpawnTeam.Player
            ? new Color(0.2f, 0.8f, 1f, 0.9f)
            : new Color(1f, 0.4f, 0.3f, 0.9f);

        Gizmos.color = c;
        Gizmos.DrawWireSphere(transform.position, gizmoRadius);

        // крестик в центре
        float s = gizmoRadius * 0.6f;
        Gizmos.DrawLine(transform.position + Vector3.left * s,  transform.position + Vector3.right * s);
        Gizmos.DrawLine(transform.position + Vector3.up   * s,  transform.position + Vector3.down  * s);

        #if UNITY_EDITOR
        if (drawLabel)
        {
            UnityEditor.Handles.color = c;
            UnityEditor.Handles.Label(transform.position + Vector3.up * (gizmoRadius + 0.1f),
                team == SpawnTeam.Player ? "PlayerSpawn" : "EnemySpawn");
        }
        #endif
    }
}
