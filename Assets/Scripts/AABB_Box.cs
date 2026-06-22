using UnityEngine;

public enum BoxType { Player, Ground, Obstacle, FallCollider }

public class AABB_Box : MonoBehaviour
{
    public BoxType type;
    public float width = 1, height = 1, depth = 1;
    public Color debugColor = Color.red;

    public AABB Bounds { get; private set; }

    void Update()
    {
        Bounds = new AABB(width, height, depth, transform.position);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = debugColor;
        Gizmos.DrawWireCube(transform.position, new Vector3(width, height, depth));
    }
}

[System.Serializable]
public struct AABB
{
    public Vector3 min, max;
    public AABB(float width, float height, float depth, Vector3 pos)
    {
        min = new Vector3(pos.x - width * .5f, pos.y - height * .5f, pos.z - depth * .5f);
        max = new Vector3(pos.x + width * .5f, pos.y + height * .5f, pos.z + depth * .5f);
    }
}