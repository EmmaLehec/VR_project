using System.Collections.Generic;
using UnityEngine;

public class WasteSpawner : MonoBehaviour
{
    [System.Serializable] public class Entry { public WasteData data; public int count = 1; }

    [SerializeField] List<Entry> wastes;          // quels déchets et combien
    [SerializeField] Transform spawnPointsParent; // ses enfants = points possibles

    void Start()
    {
        var points = new List<Transform>();
        foreach (Transform p in spawnPointsParent) points.Add(p);
        Shuffle(points);

        int i = 0;
        foreach (var e in wastes)
            for (int k = 0; k < e.count && i < points.Count; k++, i++)
            {
                var rot = Quaternion.Euler(0, Random.Range(0f, 360f), 0);
                var go = Instantiate(e.data.prefab, points[i].position, rot);
                go.GetComponent<WasteItem>().data = e.data;
                GameManager.Instance.RegisterSpawnedType(e.data.correctBin);
                Debug.Log($"{e.data.displayName} → {points[i].name}");
            }

        GameManager.Instance.RegisterSpawned(i);
    }

    static void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}