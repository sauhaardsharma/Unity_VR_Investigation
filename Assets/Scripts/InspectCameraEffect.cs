using UnityEngine;
using System.Collections;

public class InspectCameraEffect : MonoBehaviour
{
    public static InspectCameraEffect Instance;

    [Header("Animation Settings")]
    public float zoomInAmount = 0.3f;
    public float zoomInDuration = 0.2f;
    public float holdDuration = 0.3f;
    public float zoomOutDuration = 0.3f;

    private Vector3 originalLocalPosition;
    private bool isAnimating = false;

    void Awake()
    {
        Instance = this;
        originalLocalPosition = transform.localPosition;
    }

    public void PlayInspectEffect(Vector3 targetWorldPosition)
    {
        if (!isAnimating)
            StartCoroutine(InspectRoutine(targetWorldPosition));
    }

    IEnumerator InspectRoutine(Vector3 targetWorldPosition)
    {
        isAnimating = true;

        // Direction from camera towards the evidence object in local space
        Vector3 directionToTarget = (targetWorldPosition - transform.position).normalized;
        Vector3 zoomedPosition = originalLocalPosition + transform.parent.InverseTransformDirection(directionToTarget) * zoomInAmount;

        // Zoom in
        float t = 0f;
        while (t < zoomInDuration)
        {
            t += Time.deltaTime;
            transform.localPosition = Vector3.Lerp(originalLocalPosition, zoomedPosition, t / zoomInDuration);
            yield return null;
        }
        transform.localPosition = zoomedPosition;

        // Hold
        yield return new WaitForSeconds(holdDuration);

        // Zoom out
        t = 0f;
        while (t < zoomOutDuration)
        {
            t += Time.deltaTime;
            transform.localPosition = Vector3.Lerp(zoomedPosition, originalLocalPosition, t / zoomOutDuration);
            yield return null;
        }
        transform.localPosition = originalLocalPosition;

        isAnimating = false;
    }
}