using System.Globalization;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float health;
    public ParticleSystem deathParticle;
    public AudioClip deathClip;
    public float damageToPlayer;
    [SerializeField] private GameObject floatingTextPrefab;

    public enum EnemyType
    {
        MeleeGhost,
        Melee,
        Range
    }

    public EnemyType enemyType = EnemyType.Melee;
    
    private void Die()
    {
        if (!(health <= 0)) return;
        health = 0;
        ParticleSystem particle = Instantiate(deathParticle, transform.position, Quaternion.identity);
        particle.Play();
        gameObject.SetActive(false);
        particle.gameObject.AddComponent<AudioSource>().PlayOneShot(deathClip);
        Destroy(particle, 2.5f);
    }

    public void TakeDamage(float damage)
    {
        Debug.Log("Took " + damage + " damage!");
        health -= damage;
        ShowDamage(damage.ToString(CultureInfo.InvariantCulture));
    }

    private void ShowDamage(string text)
    {
        if (floatingTextPrefab)
        {
            GameObject prefab = Instantiate(floatingTextPrefab, transform.position, Quaternion.identity);
            prefab.GetComponentInChildren<TextMesh>().text = text;
            Destroy(prefab, 2f);
        }
    }
    private void Update()
    {
        Die();
    }

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("PlayerObject")) return;
        if (enemyType == EnemyType.MeleeGhost)
        {
            GameManager.instance.SetHealth(GameManager.instance.GetHealth() - damageToPlayer * Time.deltaTime);
        }
    }

    private void OnCollisionStay(Collision other)
    {
        if (!other.collider.CompareTag("PlayerObject")) return;
        if (enemyType == EnemyType.Melee)
        {
            GameManager.instance.SetHealth(GameManager.instance.GetHealth() - damageToPlayer * Time.deltaTime);
        }
    }
}
