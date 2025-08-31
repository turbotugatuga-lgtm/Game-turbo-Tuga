using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    public enum State { Patrol, Chase }
    public State state = State.Patrol;
    public Transform[] waypoints;
    public float visionDistance = 12f;

    private int current;
    private NavMeshAgent agent;
    private Transform player;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (waypoints != null && waypoints.Length > 0) agent.SetDestination(waypoints[0].position);
    }

    void Update()
    {
        if (!player) return;

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist < visionDistance) state = State.Chase; else state = State.Patrol;

        if (state == State.Chase) agent.SetDestination(player.position);
        else
        {
            if (!agent.pathPending && agent.remainingDistance < 0.5f)
            {
                current = (current + 1) % waypoints.Length;
                agent.SetDestination(waypoints[current].position);
            }
        }
    }

    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Player"))
        {
            var pc = col.gameObject.GetComponent<PlayerController>();
            if (pc && (pc.shield == null || !pc.shield.active))
            {
                GameManager.Instance.PlayerHit();
            }
        }
    }
}
