using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Inventory))]
public class PlayerMover : MonoBehaviour
{
    [Min(0)] public float speed = 5f;
    public GameUI ui;

    private Rigidbody body;
    private Inventory bag;
    private Vector3 direction;
    private NearbyInteractable target;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        bag = GetComponent<Inventory>();
    }

    private void Start()
    {
        ui.ShowInventory(bag);
    }

    private void Update()
    {
        if (Time.timeScale == 0) return;

        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        direction = new Vector3(x, 0, z).normalized;

        if (target != null && Input.GetKeyDown(KeyCode.E))
        {
            target.Interact(bag);
            ui.ShowInventory(bag);
        }
    }

    private void FixedUpdate()
    {
        body.linearVelocity = direction * speed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out NearbyInteractable obj))
            target = obj;
    }

    private void OnTriggerExit(Collider other)
    {
        if (target != null && other.gameObject == target.gameObject)
            target = null;
    }
}
