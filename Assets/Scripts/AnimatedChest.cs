using UnityEngine;

public class AnimatedChest : NearbyInteractable
{
    public Animator animator;
    public ItemDefinition item;

    private bool isOpen;
    private bool busy;

    public override void Interact(Inventory bag)
    {
        if (busy) return;

        busy = true;
        isOpen = !isOpen;
        animator.SetTrigger(isOpen ? "Open" : "Close");

        if (item != null && bag.TryAdd(item))
            item = null;
    }

    public void FinishAnimation()
    {
        busy = false;
    }
}
