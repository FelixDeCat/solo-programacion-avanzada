using UnityEngine;

public class OctreeNode
{
    public Bounds bounds;
    public OctreeNode[] children;
    public bool isDivided = false;
    public GameObject terrainChunk;
    public bool IsLeaf => children == null;

    public OctreeNode(Bounds bounds)
    {
        this.bounds = bounds;
    }

    public void Subdivide()
    {
        Vector3 size = bounds.size / 2;
        Vector3 center = bounds.center;

        children = new OctreeNode[8];

        for (int i = 0; i < 8; i++)
        {
            Vector3 newCenter = center + new Vector3
                (
                (i & 1) == 0 ? -size.x / 2 : size.x / 2,
                (i & 2) == 0 ? -size.y / 2 : size.y / 2,
                (i & 4) == 0 ? -size.z / 2 : size.z / 2
                );

            children[i] = new OctreeNode(new Bounds(newCenter, size));
        }

        isDivided = true;
    }


}
