
using System.Collections;
using UnityEngine;
using System;

public class Spawner : MonoBehaviour
{
    [System.Serializable]
    public struct SpawnableObject
    {
        public GameObject prefab;

        [Range(0f, 1f)]
        public float spawnChance;

        public float verticalOffset;
    }

    [Header("Individual Objects")]
    public SpawnableObject[] objects;

    [Header("Combined Spawn")]
    public GameObject cactusPrefab;
    public GameObject waterBottlePrefab;

    [Range(0f, 1f)]
    public float combinedSpawnChance = 0.10f;

    public float bottleHeightAboveCactus = 1.5f;

    [Header("Mile 2 Cactus Replacement Prefabs")]
    public GameObject[] mile2RockPrefabs;

    [Header("Mile 2 Parrot Flock")]
    public GameObject parrotFlockPrefab;

    [Range(0f, 1f)]
    public float parrotFlockSpawnChance = 0.10f;

    [Header("Mile 3 Aftershock Rocks")]
    public GameObject jumpRockPrefab;
    public GameObject slideRockPrefab;

    public CameraShake cameraShake;

    [Min(0f)]
    public float aftershockInitialDelay = 3f;

    [Min(0f)]
    public float warningDelay = 0.8f;

    [Min(0.1f)]
    public float aftershockInterval = 4.5f;

    [Min(0f)]
    public float jumpRockVerticalOffset = 0f;

    [Min(0f)]
    public float slideRockVerticalOffset = 0.55f;

    [Min(0f)]
    public float cameraShakeDuration = 0.4f;

    [Min(0f)]
    public float cameraShakeMagnitude = 0.12f;

    [Header("Audio - Optional Local Overrides")]
    public AudioClip parrotFlockSpawnSound;
    public AudioClip aftershockWarningSound;
    public AudioClip aftershockRockSpawnSound;
    public AudioClip emergencyPickupSpawnSound;

    [Header("Rare Emergency Recovery Pickup")]
    public GameObject emergencyRecoveryPrefab;

    [Range(0f, 1f)]
    public float emergencyRecoverySpawnChance = 0.01f;

    public float emergencyRecoveryMinVerticalOffset = 0f;
    public float emergencyRecoveryMaxVerticalOffset = 2f;

    [Header("Spawn Timing")]
    public float minSpawnRate = 1f;
    public float maxSpawnRate = 2f;

    [Header("Water Bottle Fairness")]
    public float minimumBottleSpacing = 8f;

    public float mile1BottleInterval = 20f;
    public float mile2BottleInterval = 25f;
    public float mile3BottleInterval = 30f;

    [Header("Hazard Spacing")]
    [Min(0f)]
    public float minimumHazardSpacing = 3f;

    private float timeSinceLastBottle;
    private float timeSinceLastHazard = 999f;

    private Coroutine aftershockRoutine;
    private bool nextRockIsJumpRock = true;

    // Local clip override first; otherwise centralized AudioManager.
    private void PlaySound(AudioClip clip, Action<AudioManager> fallback = null)
    {
        AudioManager audioManager = AudioManager.Instance;

        if (clip != null)
        {
            if (audioManager != null)
                audioManager.PlaySFX(clip);

            return;
        }

        if (audioManager != null)
            fallback?.Invoke(audioManager);
    }

    private void OnEnable()
    {
        timeSinceLastBottle = 0f;
        timeSinceLastHazard = 999f;

        nextRockIsJumpRock = true;

        ScheduleNextSpawn();
    }

    private void OnDisable()
    {
        CancelInvoke();
        StopAllCoroutines();

        aftershockRoutine = null;
    }

    private void Update()
    {
        if (GameManager.Instance == null ||
            !GameManager.Instance.IsRunActive)
        {
            return;
        }

        timeSinceLastBottle += Time.deltaTime;
        timeSinceLastHazard += Time.deltaTime;

        if (GameManager.Instance.CurrentMile == 3)
        {
            if (aftershockRoutine == null)
            {
                aftershockRoutine =
                    StartCoroutine(AftershockRoutine());
            }
        }
        else if (aftershockRoutine != null)
        {
            StopCoroutine(aftershockRoutine);
            aftershockRoutine = null;
        }
    }

    private IEnumerator AftershockRoutine()
    {
        if (cameraShake == null)
            cameraShake = FindObjectOfType<CameraShake>();

        yield return new WaitForSeconds(aftershockInitialDelay);

        while (GameManager.Instance != null &&
               GameManager.Instance.IsRunActive &&
               GameManager.Instance.CurrentMile == 3)
        {
            while (timeSinceLastHazard < minimumHazardSpacing)
            {
                yield return null;

                if (GameManager.Instance == null ||
                    !GameManager.Instance.IsRunActive ||
                    GameManager.Instance.CurrentMile != 3)
                {
                    aftershockRoutine = null;
                    yield break;
                }
            }

            PlaySound(
                aftershockWarningSound,
                audioManager => audioManager.PlayAftershockWarning()
            );

            if (cameraShake != null)
            {
                cameraShake.Shake(
                    cameraShakeDuration,
                    cameraShakeMagnitude
                );
            }

            yield return new WaitForSeconds(warningDelay);

            if (GameManager.Instance == null ||
                !GameManager.Instance.IsRunActive ||
                GameManager.Instance.CurrentMile != 3)
            {
                aftershockRoutine = null;
                yield break;
            }

            if (timeSinceLastHazard >= minimumHazardSpacing)
            {
                SpawnAftershockRock();
                timeSinceLastHazard = 0f;
            }

            yield return new WaitForSeconds(aftershockInterval);
        }

        aftershockRoutine = null;
    }

    private void SpawnAftershockRock()
    {
        GameObject selectedPrefab;
        float verticalOffset;

        if (nextRockIsJumpRock)
        {
            selectedPrefab = jumpRockPrefab;
            verticalOffset = jumpRockVerticalOffset;
        }
        else
        {
            selectedPrefab = slideRockPrefab;
            verticalOffset = slideRockVerticalOffset;
        }

        if (selectedPrefab != null)
        {
            Vector3 position =
                transform.position +
                Vector3.up * verticalOffset;

            Instantiate(
                selectedPrefab,
                position,
                Quaternion.identity
            );

            PlaySound(
                aftershockRockSpawnSound,
                audioManager => audioManager.PlayRockFall()
            );
        }

        nextRockIsJumpRock = !nextRockIsJumpRock;
    }

    public void SetSpawnRates(float minimum, float maximum)
    {
        minSpawnRate = Mathf.Max(0.1f, minimum);
        maxSpawnRate = Mathf.Max(minSpawnRate, maximum);

        if (isActiveAndEnabled)
        {
            CancelInvoke(nameof(Spawn));
            ScheduleNextSpawn();
        }
    }

    private float GetGuaranteedBottleInterval()
    {
        if (GameManager.Instance == null)
            return mile1BottleInterval;

        switch (GameManager.Instance.CurrentMile)
        {
            case 1:
                return mile1BottleInterval;
            case 2:
                return mile2BottleInterval;
            case 3:
                return mile3BottleInterval;
            default:
                return mile3BottleInterval;
        }
    }

    private void ScheduleNextSpawn()
    {
        Invoke(
            nameof(Spawn),
            UnityEngine.Random.Range(minSpawnRate, maxSpawnRate)
        );
    }

    private void Spawn()
    {
        if (GameManager.Instance == null ||
            !GameManager.Instance.IsRunActive)
        {
            return;
        }

        if (timeSinceLastBottle >= GetGuaranteedBottleInterval())
        {
            SpawnWaterBottle();
            ScheduleNextSpawn();
            return;
        }

        if (GameManager.Instance.CurrentMile == 2 &&
            parrotFlockPrefab != null &&
            timeSinceLastHazard >= minimumHazardSpacing &&
            UnityEngine.Random.value < parrotFlockSpawnChance)
        {
            Instantiate(
                parrotFlockPrefab,
                transform.position,
                Quaternion.identity
            );

            PlaySound(
                parrotFlockSpawnSound,
                audioManager => audioManager.PlayParrotFlock()
            );

            timeSinceLastHazard = 0f;

            ScheduleNextSpawn();
            return;
        }

        if (emergencyRecoveryPrefab != null &&
            UnityEngine.Random.value < emergencyRecoverySpawnChance)
        {
            SpawnEmergencyRecovery();
            ScheduleNextSpawn();
            return;
        }

        float roll = UnityEngine.Random.value;

        if (roll < combinedSpawnChance &&
            timeSinceLastHazard >= minimumHazardSpacing)
        {
            if (timeSinceLastBottle >= minimumBottleSpacing)
                SpawnCombined();
            else
                SpawnIndividualEvent();
        }
        else
        {
            SpawnIndividualEvent();
        }

        ScheduleNextSpawn();
    }

    private void SpawnEmergencyRecovery()
    {
        float verticalOffset = UnityEngine.Random.Range(
            emergencyRecoveryMinVerticalOffset,
            emergencyRecoveryMaxVerticalOffset
        );

        Vector3 position = transform.position +
            Vector3.up * verticalOffset;

        Instantiate(
            emergencyRecoveryPrefab,
            position,
            Quaternion.identity
        );

        PlaySound(
            emergencyPickupSpawnSound,
            audioManager => audioManager.PlayRecoveryAvailable()
        );

        Debug.Log("Rare Emergency Recovery pickup spawned!");
    }

    private void SpawnIndividualEvent()
    {
        float individualRoll = UnityEngine.Random.value;
        SpawnIndividual(individualRoll);
    }

    private void SpawnCombined()
    {
        if (cactusPrefab == null || waterBottlePrefab == null)
            return;

        Vector3 cactusPosition = transform.position;

        SpawnCactusOrMile2Replacement(cactusPosition);

        Vector3 bottlePosition = cactusPosition +
            Vector3.up * bottleHeightAboveCactus;

        Instantiate(
            waterBottlePrefab,
            bottlePosition,
            Quaternion.identity
        );

        timeSinceLastBottle = 0f;
        timeSinceLastHazard = 0f;
    }

    private void SpawnWaterBottle()
    {
        if (waterBottlePrefab == null)
            return;

        Vector3 position = transform.position;

        foreach (SpawnableObject obj in objects)
        {
            if (obj.prefab == waterBottlePrefab)
            {
                position += Vector3.up * obj.verticalOffset;
                break;
            }
        }

        Instantiate(
            waterBottlePrefab,
            position,
            Quaternion.identity
        );

        timeSinceLastBottle = 0f;
    }

    private void SpawnIndividual(float roll)
    {
        foreach (SpawnableObject obj in objects)
        {
            if (roll < obj.spawnChance)
            {
                if (obj.prefab != null)
                {
                    if (obj.prefab != waterBottlePrefab &&
                        timeSinceLastHazard < minimumHazardSpacing)
                    {
                        return;
                    }

                    if (obj.prefab == waterBottlePrefab &&
                        timeSinceLastBottle < minimumBottleSpacing)
                    {
                        return;
                    }

                    Vector3 position = transform.position +
                        Vector3.up * obj.verticalOffset;

                    if (obj.prefab == cactusPrefab)
                    {
                        SpawnCactusOrMile2Replacement(position);
                    }
                    else
                    {
                        Instantiate(
                            obj.prefab,
                            position,
                            Quaternion.identity
                        );
                    }

                    if (obj.prefab == waterBottlePrefab)
                        timeSinceLastBottle = 0f;
                    else
                        timeSinceLastHazard = 0f;
                }

                return;
            }

            roll -= obj.spawnChance;
        }
    }

    private void SpawnCactusOrMile2Replacement(Vector3 position)
    {
        GameObject prefabToSpawn = cactusPrefab;

        if (GameManager.Instance != null &&
            GameManager.Instance.CurrentMile == 2 &&
            mile2RockPrefabs != null &&
            mile2RockPrefabs.Length > 0)
        {
            for (int attempt = 0; attempt < mile2RockPrefabs.Length; attempt++)
            {
                GameObject candidate = mile2RockPrefabs[
                    UnityEngine.Random.Range(0, mile2RockPrefabs.Length)
                ];

                if (candidate != null)
                {
                    prefabToSpawn = candidate;
                    break;
                }
            }
        }

        if (prefabToSpawn != null)
        {
            Instantiate(
                prefabToSpawn,
                position,
                Quaternion.identity
            );
        }
    }
}
