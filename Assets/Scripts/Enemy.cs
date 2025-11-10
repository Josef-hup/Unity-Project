using UnityEngine;

public class Enemy : MonoBehaviour
{
    public GameObject bulletPrefab;

    public float minFireRate = 2f;
    public float maxFireRate = 5f;
    private float nextFireTime;

    public int scoreValue = 10;

    void Start()
    {
        SetNextFireTime();
    }

    void Update()
    {

        if (IsBottomEnemy() && Time.time >= nextFireTime)
        {
            Shoot();
            SetNextFireTime();
        }
    }

    bool IsBottomEnemy()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 0.3f);
        foreach (var hit in hits)
        {
            if (hit.gameObject != gameObject && hit.CompareTag("Enemy"))
            {
                if (hit.transform.position.y < transform.position.y)
                {
                    return false;
                }
            }
        }
        return true; 
    }

    void Shoot()
    {
        if (bulletPrefab != null)
        {
            Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        }
    }

    void SetNextFireTime()
    {
        nextFireTime = Time.time + Random.Range(minFireRate, maxFireRate);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerBullet"))
        {
            //GameManager.instance.AddScore(scoreValue);

            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}
