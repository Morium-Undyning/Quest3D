using UnityEngine;
using UnityEngine.AI;

public class PlayerMovement : MonoBehaviour
{
    NavMeshAgent agent;
    LineRenderer lineRenderer;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        lineRenderer = GetComponent<LineRenderer>();
    }

    void Move()
    {
        lineRenderer.SetPosition(0,transform.position);
        lineRenderer.SetPosition(1,transform.position+agent.velocity);

        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 dest = (new Vector3(x,0,z).normalized)+transform.position;

       // agent.SetDestination();

        if (agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            agent.SetDestination(dest);
        }
        else
        {
            Debug.LogWarning("јгент еще не на NavMesh!");
        }
    }
    
    void Update()
    {
        Move();

        
    }
}
