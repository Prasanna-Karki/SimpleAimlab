using UnityEngine;

public class Target : MonoBehaviour
{
    [Header("Settings")]
    public int scoreValue = 10;
    public float lifeTime = 3f;
    public GameObject hitEffectPrefab;

    private void Start()
    {
        // Auto-despawn if not hit in time (keeps the lab fast-paced)
        Destroy(gameObject, lifeTime);
    }

    // Called by GunController's raycast when this target is shot
    public void Hit()
    {
        if (hitEffectPrefab != null)
        {
            GameObject fx = Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
            Destroy(fx, 1f);
        }

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.AddScore(scoreValue);

        Destroy(gameObject);
    }
}
