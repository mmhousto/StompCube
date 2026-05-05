using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class EnemyAI : MonoBehaviour, IDamageable
{

    private NavMeshAgent ai;
    private MeshRenderer meshRenderer;

    public Transform player;
    public Slider healthBar;
    public Material flashColor;
    Material current;
    public bool isGrounded;
    private bool flashing;
    

    public int Health { get; set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Health = 100;
        healthBar.value = Health;
        player = GameObject.FindWithTag("Player").transform;
        ai = GetComponent<NavMeshAgent>();
        meshRenderer = GetComponent<MeshRenderer>();
        current = meshRenderer.material;
    }

    // Update is called once per frame
    void Update()
    {
        if(ai.isActiveAndEnabled && ai.isOnNavMesh)
            ai.SetDestination(player.position);

        //isGrounded = Physics.CheckSphere(transform.position, 5f, LayerMask.NameToLayer("Ground"));
        if(flashing == false && meshRenderer.material != current)
        {
            meshRenderer.material = current;
        }
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
        healthBar.value = Health;
        StartCoroutine(Flash());
        //Debug.Log("Enemy Take Damage", gameObject);
        if (Health <= 0)
        {
            ScoreManager.score++; //Score increased by 1 points
            Destroy(gameObject);
        }

    }

    public void EnableNavMeshAI()
    {
        if (ai != null)
        {
            ai.enabled = true;
        }
    }

    public void DisableNavMeshAI()
    {
        if (ai != null)
        {
            ai.enabled = false;
        }
    }

    IEnumerator Flash()
    {
        flashing = true;
        meshRenderer.material = flashColor;
        yield return new WaitForSeconds(0.15f);
        meshRenderer.material = current;
        flashing = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground") && isGrounded != true)
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            isGrounded = false;
        }
    }
}
