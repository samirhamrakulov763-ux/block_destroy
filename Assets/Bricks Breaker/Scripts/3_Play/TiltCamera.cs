using UnityEngine;
using System.Collections;

public class TiltCamera : MonoBehaviour
{
    [SerializeField] private float shakePower = 0.02f;
    [SerializeField] private float shakeDuration = 0.2f;

    private bool isShaking;
    private Vector3 initialPosition;

    private void Start()
    {
        initialPosition = transform.localPosition;
    }

    public void Shaking(float powerMultiplier = 1f)
    {
        StartCoroutine(ShakingCo(powerMultiplier));
    }

    private IEnumerator ShakingCo(float powerMultiplier)
    {
        isShaking = true;
        float elapsed = 0f;
        float currentPower = shakePower * powerMultiplier;

        while (elapsed < shakeDuration)
        {
            Vector3 pos = initialPosition + Random.insideUnitSphere * currentPower;
            pos.z = initialPosition.z;
            transform.localPosition = pos;

            elapsed += Time.deltaTime;
            yield return null;
        }

        isShaking = false;
        transform.localPosition = initialPosition;
    }

    private void Update()
    {
        if (!isShaking)
        {
            transform.localPosition = initialPosition;
        }
    }
}