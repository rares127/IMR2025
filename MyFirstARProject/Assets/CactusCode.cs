using UnityEngine;
using System.Collections;

public class CactusCode : MonoBehaviour
{
    public Animator mAnimator;
    public Transform otherCactus;
    public float attackDistance = 0.4f;
    public float attackDuration = 1.633f;
    public float attackDamage = 20f;

    private bool isAttacking = false;
    private CharacterStats otherStats;
    private CharacterStats myStats;

    void Start()
    {
        if (mAnimator == null)
            mAnimator = GetComponent<Animator>();

        if (myStats == null)
            myStats = GetComponent<CharacterStats>();

        if (otherCactus == null)
        {
            CactusCode[] all = FindObjectsOfType<CactusCode>();
            foreach (var c in all)
            {
                if (c != this)
                {
                    otherCactus = c.transform;
                    break;
                }
            }
        }

        if (otherCactus != null)
        {
            otherStats = otherCactus.GetComponent<CharacterStats>();
        }
    }

    void Update()
    {
        if (mAnimator == null || otherCactus == null || isAttacking || myStats.currentHealth <= 0)
            return;

        float distance = Vector3.Distance(transform.position, otherCactus.position);

        if (distance <= attackDistance && otherStats != null && otherStats.currentHealth > 0 && distance != 0)
        {
            StartCoroutine(PlayAttack());
        }
    }

    IEnumerator PlayAttack()
    {
        isAttacking = true;
        mAnimator.SetBool("isAttacking", true);

        if (otherStats != null)
        {
            if (otherStats.currentHealth > 0)
                otherStats.TakeDamage(attackDamage);
        }

        yield return new WaitForSeconds(attackDuration);

        isAttacking = false;
        mAnimator.SetBool("isAttacking", false);
    }
}
