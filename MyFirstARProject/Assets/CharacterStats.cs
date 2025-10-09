using UnityEngine;

public class CharacterStats : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth;
    private Animator mAnimator;

    void Start()
    {
        currentHealth = maxHealth;
        mAnimator = GetComponent<Animator>();
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth < 0f) currentHealth = 0f;

        Debug.Log(name + " HP: " + currentHealth);

        if (currentHealth == 0f)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log(name + " a murit!");
        mAnimator.SetTrigger("isDead");
    }
}
