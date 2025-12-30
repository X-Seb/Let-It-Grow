using UnityEngine;
using UnityEngine.Events;
public class Combat : MonoBehaviour
{
    [Header("Attacking")] public float attackDistance = 3f;
    public Animator swordAnimator;
    public float attackDelay = 0.4f;
    public float attackSpeed = 1f;
    public float attackDamage = 1f;
    public LayerMask attackLayer;
    public Transform playerCam;
    public AudioSource swordAttackSound;
    public AudioClip swordSwing;

    private bool attacking = false;
    private bool readyToAttack = true;
    private int attackCount;
    private static readonly int IsAttackingHash = Animator.StringToHash("IsAttacking");

    private void Attack()
    {
        if (!readyToAttack || attacking) return;
        readyToAttack = false;
        attacking = true;
        swordAnimator.SetBool(IsAttackingHash, true);
        Invoke(nameof(ResetAttack), attackSpeed);
        Invoke(nameof(AttackRaycast), attackDelay);

        swordAttackSound.pitch = Random.Range(0.9f, 1.0f);
        swordAttackSound.PlayOneShot(swordSwing);
    }

    private void ResetAttack()
    {
        attacking = false;
        readyToAttack = true;
        swordAnimator.SetBool(IsAttackingHash, false);
    }

    private void AttackRaycast()
    {
        if (Physics.Raycast(playerCam.transform.position, playerCam.transform.forward, out RaycastHit hit, attackDistance, attackLayer))
        {
            // Hit target effect here
            if (hit.transform.TryGetComponent(out Enemy enemy))
            {
                enemy.TakeDamage(attackDamage);
            }
        }
    }

    private void Update()
    {
        if (Input.GetButtonDown("Fire1")) Attack();
    }
    
}
