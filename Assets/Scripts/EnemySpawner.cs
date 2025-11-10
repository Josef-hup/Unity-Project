using UnityEngine;

public class EnemySpawner : MonoBehaviour
{

    public GameObject enemyPrefab;

    // Количество рядов и колонок врагов
    public int rows = 5;
    public int columns = 11;

    // Расстояние между врагами
    public float spacing = 0.8f;

    // Цвета для разных рядов (как в оригинальной игре)
    public Color[] rowColors = new Color[5];

    // Очки за разных врагов
    public int[] rowScores = new int[5];

    void Start()
    {
        // Настраиваем цвета рядов
        rowColors[0] = new Color(0f, 1f, 1f);    // Голубой (верхний ряд)
        rowColors[1] = new Color(1f, 0f, 1f);    // Фиолетовый
        rowColors[2] = new Color(1f, 0f, 1f);    // Фиолетовый
        rowColors[3] = new Color(1f, 1f, 0f);    // Жёлтый
        rowColors[4] = new Color(1f, 1f, 0f);    // Жёлтый (нижний ряд)

        // Настраиваем очки за разных врагов
        rowScores[0] = 30;  // Голубые дают больше всего очков
        rowScores[1] = 20;
        rowScores[2] = 20;
        rowScores[3] = 10;
        rowScores[4] = 10;  // Жёлтые дают меньше всего

        // Создаём всех врагов
        SpawnEnemies();
    }

    void SpawnEnemies()
    {
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                // Вычисляем позицию врага
                float x = col * spacing - (columns * spacing / 2f) + spacing / 2f;
                float y = 4f - row * 0.7f;

                // Создаём врага
                GameObject enemy = Instantiate(enemyPrefab, new Vector3(x, y, 0), Quaternion.identity, transform);

                // Настраиваем цвет и очки для этого ряда
                enemy.GetComponent<SpriteRenderer>().color = rowColors[row];
                enemy.GetComponent<Enemy>().scoreValue = rowScores[row];
            }
        }
    }
}
