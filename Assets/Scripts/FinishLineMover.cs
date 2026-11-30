using UnityEngine;

public class FinishLineMover : MonoBehaviour
{
    private void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsRunActive)
            return;

        transform.position +=
            GameManager.Instance.gameSpeed * Time.deltaTime * Vector3.left;
    }
}