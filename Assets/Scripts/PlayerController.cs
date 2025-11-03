using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;

    public float minX = -8f;
    public float maxX = 8f;

    public GameObject bulletPrefab;

    public Transform firePoint;

    public float fireRate = 0.5f;
    private float nextFireTime = 0f;

    void Update()
    {
       
        float move = Input.GetAxis("Horizontal");

        transform.position += new Vector3(move * speed * Time.deltaTime, 0, 0);

        float clampedX = Mathf.Clamp(transform.position.x, minX, maxX);
        transform.position = new Vector3(clampedX, transform.position.y, 0);

        if (Input.GetKeyDown(KeyCode.Space) && Time.time >= nextFireTime)
        {
            Shoot(); 
            nextFireTime = Time.time + fireRate; 
        }
    }

    void Shoot()
    {
        
        if (bulletPrefab != null && firePoint != null)
        {
            Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        }
    }
}