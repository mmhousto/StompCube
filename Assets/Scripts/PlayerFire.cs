using UnityEngine;

public class PlayerFire : MonoBehaviour
{
    public GameObject projectilePrefab;
    public Transform firePos;
    public float launchForce = 500;
    private AudioSource audioSource;
    bool isTriggerPressed = false;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        // Console
        float val = Input.GetAxis("Fire1");

        // Threshold check (0.5f is standard for a "press")
        if (val > 0.5f && !isTriggerPressed)
        {
            isTriggerPressed = true;
            Fire();
        }
        else if (val < 0.5f && isTriggerPressed)
        {
            isTriggerPressed = false;
        }

        // PC
        /*if (Input.GetButtonDown("Fire1"))
        {
            Fire();
        }*/
    }

    void Fire()
    {
        GameObject proj = Instantiate(projectilePrefab, firePos.position, firePos.rotation);
        proj.GetComponent<Rigidbody>().AddForce(transform.forward * launchForce, ForceMode.Impulse);
        audioSource.Play();
    }
}
