 using UnityEngine;
using Mirror;

public class WallSpawner : NetworkBehaviour
{
    [Header("wallSettings")]
    public GameObject WallBlockPrefab;

    public float BlockSize = 2.5f;
    [Command]
    public void CmdSpawnWall(Vector2 center, Vector2 playerPosition)
    {
        if (WallBlockPrefab == null)
        {
            Debug.LogError("WallBlockPrefab is missing!");
            return;
        }
        // Направление от игрока к точке броска
        Vector2 direction = (center - playerPosition).normalized;
        // Перпендикулярное направление
        Vector2 perpendicular = new Vector2(-direction.y, direction.x);
        // Создаём три блока
        for (int i = -1; i <= 1; i++)
        {
            Vector2 spawnPosition = center + perpendicular * (i * BlockSize);
            float angle = Mathf.Atan2(
                perpendicular.y,
                perpendicular.x
            ) * Mathf.Rad2Deg;

            Quaternion rotation = Quaternion.Euler(0, 0, angle);

            GameObject block = Instantiate(
                WallBlockPrefab,
                spawnPosition,
                rotation
            );
            NetworkServer.Spawn(block);
        }
        Debug.Log("[WALL] Wall successfully spawned!");
    }

}