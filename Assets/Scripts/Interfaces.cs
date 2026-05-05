public interface IDamageable
{
    int Health { get; set; }

    void TakeDamage(int damage);
}

public interface IInteractable
{
    bool IsInteractable { get; set; }

    void Interact();
}