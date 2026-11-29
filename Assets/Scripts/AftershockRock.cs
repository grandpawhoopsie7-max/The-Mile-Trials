
using UnityEngine;

public class AftershockRock : MonoBehaviour
{
    public enum BounceStyle
    {
        GroundBounce,
        WideArc
    }

    [Header("Bounce Style")]
    public BounceStyle bounceStyle = BounceStyle.GroundBounce;

    [Header("Ground Bounce")]
    public float bounceHeight = 0.25f;
    public float bounceSpeed = 5f;

    [Header("Wide Arc")]
    public float arcHeight = 0.55f;
    public float arcSpeed = 2.5f;

    [Header("Player Distance")]
    public float riseStartDistance = 8f;
    public float peakDistance = 3f;
    public float fallStartDistance = -3f;
    public float fallEndDistance = -8f;

    private float startingY;
    private float randomOffset;
    private Transform player;

    private void Start()
    {
        startingY = transform.position.y;
        randomOffset = Random.Range(0f, 6.28f);

        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        else
        {
            Debug.LogWarning(
                "AftershockRock could not find an object tagged Player!"
            );
        }
    }

    private void Update()
    {
        float bounce = Mathf.Abs(
            Mathf.Sin(Time.time * bounceSpeed + randomOffset)
        ) * bounceHeight;

        float height = bounce;

        if (bounceStyle == BounceStyle.WideArc)
        {
            if (player == null)
                return;

            float distance =
                transform.position.x - player.position.x;

            if (distance >= riseStartDistance)
            {
                height = bounce;
            }
            else if (distance > peakDistance)
            {
                float t = Mathf.InverseLerp(
                    riseStartDistance,
                    peakDistance,
                    distance
                );

                t = Mathf.SmoothStep(0f, 1f, t);

                height = Mathf.Lerp(bounce, arcHeight, t);
            }
            else if (distance >= fallStartDistance)
            {
                height = arcHeight;
            }
            else if (distance > fallEndDistance)
            {
                float t = Mathf.InverseLerp(
                    fallEndDistance,
                    fallStartDistance,
                    distance
                );

                t = Mathf.SmoothStep(0f, 1f, t);

                height = Mathf.Lerp(bounce, arcHeight, t);
            }
            else
            {
                height = bounce;
            }
        }

        Vector3 position = transform.position;
        position.y = startingY + height;
        transform.position = position;
    }
}
