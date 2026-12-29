using UnityEngine;

public class PlayerFreeze : MonoBehaviour
{
    [SerializeField] private Behaviour[] stopComponents; // PlayerInput, StarterAssetsInputs, ThirdPersonController
    [SerializeField] private Rigidbody rb;

    private void Start()
    {
        SetFrozen(true);
    }

    public void Unfreeze()
    {
        SetFrozen(false);
    }

    private void SetFrozen(bool frozen)
    {
        if (stopComponents != null)
        {
            foreach (var c in stopComponents)
            {
                if (c != null) c.enabled = !frozen;
            }
        }

        if (rb != null && frozen)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}