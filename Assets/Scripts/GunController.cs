using UnityEngine;
using System.Collections;

public class GunController : MonoBehaviour
{
    [Header("References")]
    public Camera fpsCamera;
    public Transform gunModel;         // The gun object itself (for recoil)
    public ParticleSystem muzzleFlash; // Small particle system at barrel tip
    public LineRenderer bulletTrail;   // Thin, short-lived line for tracer effect
    public AudioClip shootSound;

    [Header("Settings")]
    public float range = 100f;
    public float fireRate = 0.15f;
    public float recoilAmount = 0.08f;
    public float recoilRecoverySpeed = 8f;

    private AudioSource audioSource;
    private float nextFireTime = 0f;
    private Vector3 gunOriginalLocalPos;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

        if (gunModel != null)
            gunOriginalLocalPos = gunModel.localPosition;

        if (bulletTrail != null)
            bulletTrail.enabled = false;
    }

    private void Update()
    {
        if (Input.GetButtonDown("Fire1") && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Shoot();
        }

        // Smoothly recover gun position after recoil
        if (gunModel != null)
        {
            gunModel.localPosition = Vector3.Lerp(
                gunModel.localPosition,
                gunOriginalLocalPos,
                Time.deltaTime * recoilRecoverySpeed);
        }
    }

    private void Shoot()
    {
        // Muzzle flash
        if (muzzleFlash != null)
            muzzleFlash.Play();

        // Sound
        if (audioSource != null && shootSound != null)
            audioSource.PlayOneShot(shootSound);

        // Recoil kick
        if (gunModel != null)
            gunModel.localPosition -= new Vector3(0f, 0f, recoilAmount);

        // Raycast hit detection
        Vector3 origin = fpsCamera.transform.position;
        Vector3 direction = fpsCamera.transform.forward;

        if (Physics.Raycast(origin, direction, out RaycastHit hit, range))
        {
            Target target = hit.collider.GetComponent<Target>();
            if (target != null)
                target.Hit();

            if (bulletTrail != null)
                StartCoroutine(DrawTrail(muzzleFlash != null ? muzzleFlash.transform.position : origin, hit.point));
        }
        else if (bulletTrail != null)
        {
            Vector3 endPoint = origin + direction * range;
            StartCoroutine(DrawTrail(muzzleFlash != null ? muzzleFlash.transform.position : origin, endPoint));
        }
    }

    private IEnumerator DrawTrail(Vector3 start, Vector3 end)
    {
        bulletTrail.enabled = true;
        bulletTrail.SetPosition(0, start);
        bulletTrail.SetPosition(1, end);
        yield return new WaitForSeconds(0.04f);
        bulletTrail.enabled = false;
    }
}
