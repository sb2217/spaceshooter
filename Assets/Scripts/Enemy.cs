using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 2f;
    public int health = 2;
    public int damage = 20;
    public int scoreValue = 10;

    public float destroyY = -6f;

    public bool moveSideways = false;
    public float sideSpeed = 2f;
    public float sideAmount = 1f;

    public AudioClip explosionSound;

    private float startX;

    void Start()
    {
        startX = transform.position.x;
    }

    void Update()
    {
        Vector3 position = transform.position;

        position.y -= speed * Time.deltaTime;

        if (moveSideways)
        {
            position.x = startX + Mathf.Sin(Time.time * sideSpeed) * sideAmount;
        }

        transform.position = position;

        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }

    public void TakeDamage(int laserDamage)
    {
        health -= laserDamage;

        if (health <= 0) Die();
    }

    void Die()
    {
        AudioSource.PlayClipAtPoint(explosionSound, transform.position);

        FindAnyObjectByType<GameManager>().AddScore(scoreValue);

        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerHealth>().TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
