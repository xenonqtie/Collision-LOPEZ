using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CollisionManager : MonoBehaviour
{
    private List<AABB_Box> bounds = new();

    void Start() => bounds = FindObjectsByType<AABB_Box>(FindObjectsSortMode.None).ToList();

    void Update()
    {
        var player = bounds.FirstOrDefault(b => b.type == BoxType.Player);
        if (player == null) return;

        foreach (var box in bounds)
        {
            if (box.type == BoxType.Player) continue;

            if (IsColliding(player.Bounds, box.Bounds))
            {
                player.GetComponent<PlayerController>().ResolveCollision(box);
            }
        }
    }

    public bool IsColliding(AABB a, AABB b)
    {
        return a.min.x <= b.max.x && b.min.x <= a.max.x &&
               a.min.y <= b.max.y && b.min.y <= a.max.y &&
               a.min.z <= b.max.z && b.min.z <= a.max.z;
    }
}