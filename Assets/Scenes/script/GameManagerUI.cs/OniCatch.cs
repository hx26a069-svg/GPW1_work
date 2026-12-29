using UnityEngine;
using UnityEngine.AI;

public class OniCatch : MonoBehaviour
{
    public string playerTag = "Player";

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        NavMeshAgent agent = GetComponent<NavMeshAgent>();
        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
        }

        if (GameManagerUI.Instance != null)
        {
            GameManagerUI.Instance.OnPlayerCaught();
        }
    }
}