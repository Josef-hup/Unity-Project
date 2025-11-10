using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;

    void Update()
    {
        transform.position += new Vector3(0, speed * Time.deltaTime, 0);

        if (transform.position.y > 6f)
        {
            Destroy(gameObject);
        }
    }
}
