using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyController : MonoBehaviour
{
    private GameObject indicatorObject;
    private EnemyIndicator indicator;

    [Header("Detection Settings")]
    public float detectionRadius = 10f;   // set during spawning
    public float attackRange = 2f;        // distance to trigger attack
    private Transform player;              // assigned by spawner

    [Header("Movement Settings")]
    public float chaseSpeed = 3.5f;       // speed while chasing

    [Header("Attack Settings")]
    public float attackCooldown = 2f;     // attack every 2 seconds

    private NavMeshAgent agent;
    private Animator animator;
    private bool isChasing = false;
    private bool isAttacking = false;

    private Coroutine attackRoutine; // reference to running coroutine

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        indicatorObject = transform.Find("Indicator").gameObject;
        indicator = indicatorObject.GetComponent<EnemyIndicator>();
        agent.speed = chaseSpeed;
    }

    void Update()
    {
        if (GameManager.Instance.isGameRunning == false)
        {
            // Stop chasing immediately
            if (isChasing || isAttacking)
            {
                isChasing = false;
                isAttacking = false;

                agent.ResetPath(); // clear movement
                animator.SetBool("IsChasing", false); // back to idle
            }
            return;
        }

        DetectPlayer();

        if (isChasing && !isAttacking)
        {
            ChasePlayer();
        }
    }

    void DetectPlayer()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= detectionRadius)
        {
            if (!isChasing)
            {
                isChasing = true;
                OnPlayerDetected();
            }

            // Check attack range
            if (distance <= attackRange)
            {
                if (!isAttacking)
                {
                    isAttacking = true;
                    OnAttackStart();
                }
            }
            else
            {
                if (isAttacking)
                {
                    isAttacking = false;
                    OnAttackEnd();
                }
            }
        }
        else
        {
            if (isChasing)
            {
                isChasing = false;
                OnPlayerLost();
            }
        }
    }

    void ChasePlayer()
    {
        if (agent != null && player != null)
        {
            agent.SetDestination(player.position);
        }
    }

    void OnPlayerDetected()
    {
        Debug.Log($"{gameObject.name} started chasing the player!");
        animator.SetBool("IsChasing", true); // trigger run animation
    }

    void OnPlayerLost()
    {
        Debug.Log($"{gameObject.name} stopped chasing the player.");
        agent.ResetPath();
        animator.SetBool("IsChasing", false); // back to idle
    }

    void OnAttackStart()
    {
        Debug.Log($"{gameObject.name} entered attack range!");
        agent.ResetPath(); // stop moving while attacking
        animator.SetBool("IsChasing", false); // switch to idle before attack
        // Start indicator transition (2 seconds total)
        IndicatorStart();
        // Start attack coroutine
        attackRoutine = StartCoroutine(AttackRoutine());
    }

    void OnAttackEnd()
    {
        Debug.Log($"{gameObject.name} left attack range.");
        animator.ResetTrigger("Attack");
        animator.SetBool("IsChasing", true); // resume run animation
        // Reset indicator back to green
        IndicatorReset();
        // Stop attack coroutine
        if (attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
            attackRoutine = null;
        }
    }

    private void IndicatorStart()
    {
        if (indicator != null)
        {
            indicatorObject.SetActive(true);
            indicator.StartColorTransition(attackCooldown);
        }
    }

    private void IndicatorReset()
    {
        if (indicator != null)
        {
            indicatorObject.SetActive(false);
            indicator.ResetColor();
        }
    }
    IEnumerator AttackRoutine()
    {
        yield return new WaitForSeconds(attackCooldown);
        while (isAttacking)
        {
            animator.SetTrigger("Attack"); // play attack animation
            GameManager.Instance.ReduceLife(1);
            Debug.Log($"{gameObject.name} attacks the player!");
            IndicatorReset();
            IndicatorStart();
            yield return new WaitForSeconds(attackCooldown);
        }
    }
}