using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private GameObject deathPopEffect;

    private int currentHealth;
    private Vector3 originalScale;

    private void Start()
    {
        currentHealth = maxHealth;
        originalScale = transform.localScale;
        GameManager.Instance.RegisterEnemy();
    }

    public void DecreaseHealth(float damage)
    {
        currentHealth -= Mathf.RoundToInt(damage);

        StopAllCoroutines();
        StartCoroutine(HitPop());

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private System.Collections.IEnumerator HitPop()
    {
        transform.localScale = originalScale * 1.15f;
        yield return new WaitForSeconds(0.08f);
        transform.localScale = originalScale;
    }

    private void Die()
    {
        if (deathPopEffect != null)
        {
            Instantiate(deathPopEffect, transform.position, Quaternion.identity);
        }

        GameManager.Instance.AddScore(transform.position);
        GameManager.Instance.EnemyKilled();

        Destroy(gameObject);
    }
}
