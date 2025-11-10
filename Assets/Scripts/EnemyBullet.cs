using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
<<<<<<< HEAD
    public float speed = 5f; // Скорость пули

    void Update()
    {
        // Пуля летит вниз
        transform.Translate(Vector2.down * speed * Time.deltaTime);

        // Удаляем пулю, если она улетела за экран
=======
    public float speed = 5f;

    void Update()
    {
        transform.position += new Vector3(0, -speed * Time.deltaTime, 0);

>>>>>>> 8c98d7486ab2f5264a0333fdb1434280caa162a0
        if (transform.position.y < -6f)
        {
            Destroy(gameObject);
        }
    }
<<<<<<< HEAD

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
=======
}
>>>>>>> 8c98d7486ab2f5264a0333fdb1434280caa162a0
