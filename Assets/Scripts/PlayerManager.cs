using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerManager : MonoBehaviour, IDamageable
{
    public int Health { get; set; }
    public Slider healthBar;
    public Material flashColor;
    public GameObject contextPrompt;
    private Material currentMat;
    private MeshRenderer meshRenderer;
    private bool flashing;
    private bool interacting;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Health = 100;
        healthBar.value = Health;
        meshRenderer = GetComponent<MeshRenderer>();
        currentMat = meshRenderer.material;
        contextPrompt.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (flashing == false && meshRenderer.material != currentMat)
        {
            meshRenderer.material = currentMat;
        }

        interacting = Input.GetButton("Interact");
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage(1);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Interactable"))
        {
            contextPrompt.SetActive(true);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Interactable") && other.TryGetComponent<IInteractable>(out IInteractable interactable))
        {
            if (interactable.IsInteractable && interacting)
            {
                interacting = false;
                interactable.IsInteractable = false;
                interactable.Interact();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Interactable"))
        {
            contextPrompt.SetActive(false);
        }
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
        healthBar.value = Health;
        StartCoroutine(Flash());

        if (Health <= 50)
        {
            // Health decreased to 50%
        }

        if (Health <= 0)
        {
            SceneManager.LoadScene(2);
        }
    }

    IEnumerator Flash()
    {
        flashing = true;
        meshRenderer.material = flashColor;
        yield return new WaitForSeconds(0.15f);
        meshRenderer.material = currentMat;
        flashing = false;
    }

}
