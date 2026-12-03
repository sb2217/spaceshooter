using UnityEngine;

public class BossController : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public float entrySpeed = 1.5f;
    public float stopY = 3f;

    public float moveSpeed = 2f;
    public float leftLimit = -5f;
    public float rightLimit = 5f;

    public GameObject bossBullet;
    public Transform firePoint;
    public float fireRate = 1.2f;

    public AudioClip explosionSound;

    private bool entered = false;
    private int direction = 1;
    private float nextFireTime;
    private GameManager gameManager;

    void Start()
    {
        currentHealth = maxHealth;

        gameManager = FindAnyObjectByType<GameManager>();
        gameManager.UpdateBossHealth(currentHealth, maxHealth);
    }

    void Update()
    {
        if (!entered)
        {
            Enter();
        }
        else
        {
            Move();
            Shoot();
        }
    }

    void Enter()
    {
        transform.Translate(Vector2.down * entrySpeed * Time.deltaTime);

        if (transform.position.y <= stopY)
        {
            transform.position = new Vector3(transform.position.x, stopY, transform.position.z);
            entered = true;
        }
    }

    void Move()
    {
        transform.Translate(Vector2.right * direction * moveSpeed * Time.deltaTime);

        if (transform.position.x >= rightLimit) direction = -1;
        if (transform.position.x <= leftLimit) direction = 1;
    }

    void Shoot()
    {
        if (Time.time >= nextFireTime)
        {
            Instantiate(bossBullet, firePoint.position, Quaternion.identity);
            nextFireTime = Time.time + fireRate;
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth < 0) currentHealth = 0;

        gameManager.UpdateBossHealth(currentHealth, maxHealth);

        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        AudioSource.PlayClipAtPoint(explosionSound, transform.position);
        gameManager.BossDefeated();
        Destroy(gameObject);
    }
}
