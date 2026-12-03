using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public enum PowerUpType
    {
        Health,
        Shield,
        MultiShot,
        Damage
    }

    public PowerUpType type;

    public float speed = 2f;
    public float destroyY = -6f;

    public int healAmount = 30;

    public AudioClip collectSound;

    void Update()
    {
        transform.Translate(Vector2.down * speed * Time.deltaTime);

        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GivePowerUp(other);

            AudioSource.PlayClipAtPoint(collectSound, transform.position);

            Destroy(gameObject);
        }
    }

    void GivePowerUp(Collider2D player)
    {
        PlayerHealth health = player.GetComponent<PlayerHealth>();
        PlayerShooting shooting = player.GetComponent<PlayerShooting>();

        if (type == PowerUpType.Health)
        {
            health.Heal(healAmount);
        }
        else if (type == PowerUpType.Shield)
        {
            health.ActivateShield();
        }
        else if (type == PowerUpType.MultiShot)
        {
            shooting.ActivateMultiShot();
        }
        else if (type == PowerUpType.Damage)
        {
            shooting.ActivateDamageBoost();
        }
    }
}
