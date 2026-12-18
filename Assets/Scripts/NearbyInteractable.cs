using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public abstract class NearbyInteractable : MonoBehaviour
{
    public abstract void Interact(Inventory bag);
}
