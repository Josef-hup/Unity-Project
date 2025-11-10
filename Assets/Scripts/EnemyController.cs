using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float speed = 2f;
    public float moveDownDistance = 0.5f;
    public float moveInterval = 1f;

    private float direction = 1f;
    private float nextMoveTime = 0f;

    void Update()
    {
        // Двигаем только через определённые интервалы времени
        if (Time.time >= nextMoveTime)
        {
            MoveEnemies();
            nextMoveTime = Time.time + moveInterval;
        }
    }

    void MoveEnemies()
    {
        // Проверяем границы
        bool hitBound = false;
        foreach (Transform enemy in transform)
        {
            if (enemy == null) continue;

            if (enemy.position.x >= 8.5f && direction > 0)
            {
                hitBound = true;
                break;
            }
            if (enemy.position.x <= -8.5f && direction < 0)
            {
                hitBound = true;
                break;
            }
        }

        // Если достигли края - двигаем вниз и меняем направление
        if (hitBound)
        {
            transform.position += new Vector3(0, -moveDownDistance, 0);
            direction *= -1f;
        }

        // Двигаем в сторону
        transform.position += new Vector3(direction * speed, 0, 0);
    }
}
