using UnityEngine;
using UnityEngine.Events;

/// <summary>Attach to world-space buttons, terminals and physical interactables.</summary>
public sealed class QuestWorldInteractable : MonoBehaviour
{
    public UnityEvent onInteract = new UnityEvent();
    public void Interact() { onInteract.Invoke(); }
}
