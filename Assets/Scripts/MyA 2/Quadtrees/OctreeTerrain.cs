using System.Collections.Generic;
using UnityEngine;

public class OctreeTerrain : MonoBehaviour
{
    public int depth = 4;
    public Vector3 center;
    public Vector3 size; // 100, 100, 100

    public GameObject terrainPrefab;
    OctreeNode root;


    private void Start()
    {
        root = new OctreeNode(new Bounds(center, size));
        GenerateTerrain(root, depth);
    }

    void GenerateTerrain(OctreeNode node, int currentDepth)
    {
        node.terrainChunk = Instantiate(terrainPrefab, node.bounds.center, Quaternion.identity);
        node.terrainChunk.GetComponentInChildren<Renderer>().material.color = Random.ColorHSV();
        node.terrainChunk.SetActive(false);

        if (currentDepth <= 0) return;

        node.Subdivide();
        foreach (var child in node.children)
        {
            GenerateTerrain(child, currentDepth -1);
        }
    }

    public List<GameObject> Query(Bounds area)
    {
        List<GameObject> results = new List<GameObject>();
        Query(root, area, results);
        return results;
    }

    void Query(OctreeNode node, Bounds area, List<GameObject> result)
    {
        if (!node.bounds.Intersects(area)) return;

        if (node.IsLeaf)
        {
            result.Add(node.terrainChunk);
        }
        else
        {
            foreach (var child in node.children)
            {
                Query(child, area, result);
            }
        }
    }
}
