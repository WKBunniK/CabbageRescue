using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Cart : NearbyInteractable
{
    [Min(1)] public int maxHealth = 100;
    [Min(1)] public int damage = 2;
    [Min(0.1f)] public float interval = 1.5f;
    [Min(1)] public int goal = 5;
    [Min(0)] public float speed = 0.3f;
    [Range(0, 6)] public float travelDistance = 6f;
    public GameUI ui;

    public int Health { get; private set; }
    public int Delivered { get; private set; }
    public float Progress { get; private set; }

    private Rigidbody body;
    private Vector3 start;

    private void Start()
    {
        body = GetComponent<Rigidbody>();
        start = body.position;
        Health = maxHealth;
        ui.ShowCart(this);
        InvokeRepeating(nameof(Wear), interval, interval);
    }

    private void FixedUpdate()
    {
        if (Time.timeScale == 0 || Progress >= 1 || travelDistance <= 0) return;

        Progress = Mathf.MoveTowards(Progress, 1, speed * Time.fixedDeltaTime / travelDistance);
        body.MovePosition(start + Vector3.right * (travelDistance * Progress));
    }

    private void Wear()
    {
        Health = Mathf.Max(0, Health - damage);
        ui.ShowCart(this);
        if (Health == 0) ui.Finish(false);
    }

    public override void Interact(Inventory bag)
    {
        Delivered += bag.Cabbages;
        Health = Mathf.Min(maxHealth, Health + bag.RepairPoints);
        bag.Clear();
        ui.ShowCart(this);
        if (Delivered >= goal) ui.Finish(true);
    }
}
