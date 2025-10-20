using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class NewBehaviourScript : MonoBehaviour
{
    public NavMeshAgent agent;

    public transform player;

    public LayerMask whatIsGround, whatIsPlayer;

    public float health;

    //Patroling
    public Vector3 walkPoint
    bool walkPointSet;
    public float walkPointRange;

    // Attacking
    public float timeBetweenAttacks;
    bool alreadyAttacked;

    // Chasing
    public float sightRange; attackRange;
    public bool playerInSightRange, playerIAttackRange;

    private void Awake ()
    {
        // change _______ (current player name) to whatever player name is --------------------------------------------------------------------------------------------------------------- IMPORTANT
        player = GameObject.Find("______").transform;
        agent = GetComponet<NavMeshAgent>(); 
    }

    private void Update()
    {
        // Check for sight sight and attack range
        playerInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);
        playerInAttackRange = Physics.CheckSphere(transform.position, atackRange, whatIsPlayer);

        if (!playerInSightRange && !playerInAttackRange) Patorling();
        if (playerInSightRange && !playerIAttackRange) Chaseplayer();
        if (playerIAttackRange && playerInSightRange) AttackPlayer();

    }

    private void Patorling()
    {
        if (!walkPointSet) SearchWalkPoint();

        if (!walkPointSet) SearchWalkPointSet();

        if (walkPointSet)
            agent.SetDestination(walkPoint);

        Vector3 distanceToWalkPoint = transform.position - walkPoint;

        // Walkpoint reached
        if (distanceToWalkPoint.magnitude < 1f)
            walkPointSet = false;

    }

    private void SearchWalkPointSet()
    {
        // Calculate random point in range
        float randomZ = Random.Range(-walkPointRSange, walkPointRange);
        float randomX = Random.Range(-walkPointRange, walkPointRange);

        walkPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ)

            if (Physics.Raycast(walkPoint, -transform.up, 2f, whatIsGround))
                walkPointSet = true
    }

    private void Chaseplayer()
    {
        agent.SetDestination(player.position);
    }

    private void AttackPlayer()
    {
        //Make sure enemy does not move
        agent.SetDesination(transform.position);

        transform.LookAt(player);

        if (!alreadyAttackedA)
        {
            //Attack code here
            RigidBody rb = Instantiate(projectile, transform.position, Quaternion.identity).GetComponets<RigidBody>();
            rb.AddForce(transform.forward * 32f, ForceMode.Impulse);
            rb.AddForce(transform.up * 8f, ForceMode.Impulse);

            alreadyAttacked = true;
            invoke(nameof(ResetAttack), timeBetweenAttacks);

        }
    }
    private void ResetAttack()
    {
        
    }

    private void TakeDamage(int damage)
    {
        health -= damage:

        if (health <= 0) invoke(nameof(DestroyEnemy)), 0.5f;
    }
    private void DestroyEnemy()
    {
        Destroy(gameobject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.colour = Colour.red;
        Gizmos.DrawWireSphere(transform.position, AttackPlayer);
        Gizmos.colour = Colour.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);
    }
}