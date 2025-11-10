using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    public GameObject enemyBulletPrefab;
    public float shootInterval = 3f;
    public float shootChance = 0.1f;

    private float nextShootTime = 0f;

    void Update()
    {
        if (Time.time >= nextShootTime)
        {
            TryShoot();
            nextShootTime = Time.time + shootInterval;
        }
    }

    void TryShoot()
    {
        // Собираем всех живых врагов
        foreach (Transform enemy in transform)
        {
            if (enemy == null) continue;

            Enemy enemyScript = enemy.GetComponent<Enemy>();
            if (enemyScript == null || !enemyScript.enabled) continue;

            // Случайная вероятность выстрела
            if (Random.value < shootChance)
            {
                Vector3 shootPos = enemy.position + new Vector3(0, -0.5f, 0);
                Instantiate(enemyBulletPrefab, shootPos, Quaternion.identity);
            }
        }
    }
}
