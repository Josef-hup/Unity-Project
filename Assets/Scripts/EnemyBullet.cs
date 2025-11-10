using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 5f; // Скорость пули

    void Update()
    {
        // Пуля летит вниз
        transform.Translate(Vector2.down * speed * Time.deltaTime);

        // Удаляем пулю, если она улетела за экран
        if (transform.position.y < -6f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // Если пуля попала в игрока
        if (collision.CompareTag("Player"))
        {
            // Находим скрипт PlayerHP на игроке
            PlayerHP playerHP = collision.GetComponent<PlayerHP>();

            // Если скрипт найден - отнимаем жизнь
            if (playerHP != null)
            {
                playerHP.TakeDamage(1); // Отнимаем 1 жизнь
            }

            // Уничтожаем пулю
            Destroy(gameObject);
        }

        // Если пуля попала в щит
        if (collision.CompareTag("Shield"))
        {
            // Пока просто уничтожаем пулю (щиты добавим позже)
            Destroy(gameObject);
        }
    }
}