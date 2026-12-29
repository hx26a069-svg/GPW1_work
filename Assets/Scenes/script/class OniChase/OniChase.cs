using UnityEngine;
using UnityEngine.AI;

public class OniChase : MonoBehaviour
{
    public Transform target; // 追いかける対象（PlayerArmature）
    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (target != null && agent != null)
        {
            agent.SetDestination(target.position);
        }
    }
}