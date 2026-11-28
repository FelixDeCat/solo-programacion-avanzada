using System.Collections.Generic;
using UnityEngine;

public class OctreeManager : MonoBehaviour
{

    public Transform player;
    public float activationRadius = 20f;
    public OctreeTerrain octree;

    HashSet<GameObject> _actives = new HashSet<GameObject>();

  
    void Update()
    {
        if (octree == null || player == null) return;

        Bounds viewBounds = new Bounds(player.position, Vector3.one * activationRadius);

        List<GameObject> visibleObjects = octree.Query(viewBounds);

        HashSet<GameObject> newActiveObjects = new HashSet<GameObject>(visibleObjects);


        foreach (var item in _actives)
        {
            if (!newActiveObjects.Contains(item))
            {
                item.SetActive(false);
            }
        }

        foreach (var item in newActiveObjects)
        {
            if (!_actives.Contains(item))
            {
                item.SetActive(true);
            }
        }

        _actives = newActiveObjects;
    }
}
