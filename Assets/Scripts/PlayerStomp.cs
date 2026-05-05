using System.Collections;
using UnityEngine;

public class PlayerStomp : MonoBehaviour
{
    private Rigidbody rb;
    private PlayerMovement playerMovement;
    public bool isStomping = false;
    public SphereCollider stompCollider;
    public ParticleSystem stompVFX;
    public AudioClip stompAudio;
    private AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        playerMovement = GetComponent<PlayerMovement>();
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        StompPlayer();
    }

    private void StompPlayer()
    {
        if (Input.GetButtonDown("Stomp") && isStomping == false && playerMovement.isGrounded == false)
        {
            stompVFX.Stop();
            stompVFX.gameObject.SetActive(false);
            stompCollider.enabled = true;
            isStomping = true;
            rb.linearVelocity = new Vector3(0, -50f, 0);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy") && isStomping)
        {
            Vector3 explosionPos = transform.position;
            Collider[] colliders = Physics.OverlapSphere(explosionPos, 4f);
            foreach (Collider hit in colliders)
            {
                if (!hit.CompareTag("Enemy")) continue;
                EnemyAI enemyAI = hit.GetComponent<EnemyAI>();
                enemyAI.TakeDamage(25);
                enemyAI.DisableNavMeshAI();
                Rigidbody rb = hit.GetComponent<Rigidbody>();
                rb.isKinematic = false;
                if (rb != null)
                    rb.AddExplosionForce(1000, explosionPos, 10, 1f);
                StartCoroutine(ResetRB(rb));
            }

            //Rigidbody otherRB = other.GetComponent<Rigidbody>();
            //otherRB.isKinematic = false;
            //otherRB.AddExplosionForce(500, transform.position, 10f, 1.5f, ForceMode.Impulse);
            audioSource.PlayOneShot(stompAudio);
            stompVFX.gameObject.SetActive(true);
            stompCollider.enabled = false;
            isStomping = false;
        }
        else if (isStomping)
        {
            audioSource.PlayOneShot(stompAudio);
            stompVFX.gameObject.SetActive(true);
            stompCollider.enabled = false;
            isStomping = false;
        }


    }

    IEnumerator ResetRB(Rigidbody enemyRb)
    {
        yield return new WaitForSeconds(1f);
        if (enemyRb != null)
        {
            EnemyAI enemyAI = enemyRb.gameObject.GetComponent<EnemyAI>();
            while (!enemyAI.isGrounded)
            {
                yield return null;
            }
            enemyRb.angularVelocity = Vector3.zero;
            enemyRb.linearVelocity = Vector3.zero;
            enemyRb.isKinematic = true;
            enemyAI.EnableNavMeshAI();
        }

    }
}
