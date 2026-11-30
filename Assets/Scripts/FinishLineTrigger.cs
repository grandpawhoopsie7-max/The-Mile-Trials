using UnityEngine;

public class FinishLineTrigger : MonoBehaviour
{
    private bool hasTriggered;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered || !other.GetComponentInParent<Player>())
            return;

        hasTriggered = true;
        GameManager.Instance.FinishLineCrossed();
    }
}