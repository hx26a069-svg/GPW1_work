using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    [Header("プレイヤー判定用タグ")]
    public string playerTag = "Player";

    private bool hasTriggered = false;

    void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;

        // プレイヤー本体、またはその子オブジェクトが触れたらクリア
        if (other.CompareTag(playerTag) || other.transform.root.CompareTag(playerTag))
        {
            hasTriggered = true;
            if (GameManagerUI.Instance != null)
            {
                GameManagerUI.Instance.OnGoalReached();
            }
        }
    }
}