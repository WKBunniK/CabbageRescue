using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ChestSpawner : MonoBehaviour
{
    public AnimatedChest prefab;
    public Cart cart;
    public ItemDefinition cabbage;
    public ItemDefinition repairKit;
    [Min(1)] public int count = 8;

    public Transform player;
    [Min(0)] public int extraCount = 3;
    [Min(0)] public float reserveRadius = 8.5f;
    [Min(0)] public float playerClearance = 2.5f;
    [Range(0, 1)] public float cabbageChance = 0.5f;

    private readonly List<Transform> points = new List<Transform>();
    private int added;

    private void Awake()
    {
        foreach (Transform point in transform)
            points.Add(point);

        cart.goal = Mathf.Min(cart.goal, points.Count);
        int total = Mathf.Clamp(count, cart.goal, points.Count);

        // Оставляем точки у маршрута и одну запасную, если на точке стоит игрок.
        int reserve = Mathf.Min(extraCount + 1, points.Count - total);
        var reserved = points
            .Where(p => Vector3.Distance(p.position, transform.position) <= reserveRadius)
            .OrderBy(p => Random.value)
            .Take(reserve).ToList();
        points.RemoveAll(reserved.Contains);

        for (int i = 0; i < total; i++)
            Spawn(points, i < cart.goal ? cabbage : repairKit);

        points.AddRange(reserved);
    }

    private void Update()
    {
        if (Time.timeScale == 0 || added >= extraCount || points.Count == 0) return;
        if (cart.Progress < (added + 1f) / (extraCount + 1f)) return;

        var nearby = points
            .Where(p => Vector3.Distance(p.position, player.position) >= playerClearance)
            .OrderBy(p => Vector3.Distance(p.position, cart.transform.position))
            .Take(2).ToList();
        if (nearby.Count == 0) return;

        Spawn(nearby, Random.value < cabbageChance ? cabbage : repairKit);
        added++;
    }

    private void Spawn(List<Transform> choices, ItemDefinition item)
    {
        Transform point = choices[Random.Range(0, choices.Count)];
        points.Remove(point);
        AnimatedChest chest = Instantiate(prefab, point.position, point.rotation);
        chest.item = item;
    }
}
