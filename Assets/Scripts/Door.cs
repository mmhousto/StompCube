using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    public bool IsInteractable { get; set; }
    private bool isOpen = false;
    private Animator anim;

    private void Start()
    {
        anim = GetComponent<Animator>();
        IsInteractable = true;
    }

    public void Interact()
    {
        isOpen = !isOpen;
        anim.SetBool("open", isOpen);
        Invoke(nameof(ResetInteractable), 2f);
    }

    private void ResetInteractable()
    {
        IsInteractable = true;
    }

}
