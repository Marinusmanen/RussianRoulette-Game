using UnityEngine;
using DG.Tweening;

public class RotateChamber6 : MonoBehaviour
{
    [Tooltip("Degrees to rotate when interacting with chamber 6 (default = 60)")]
    [SerializeField] private float rotationAngle = -60f;

    [Tooltip("Duration of the rotation in seconds")]
    [SerializeField] private float duration = 0.5f;

    [Tooltip("Easing for the rotation tween")]
    [SerializeField] private Ease ease = Ease.OutQuad;

    public void RotateChamber6Logic()
    {
        Debug.Log("Chamber 6 has been interacted with");

        // Kill any existing tweens affecting this transform to avoid stacking rotations.
        // This ensures each interaction produces a single, clean rotation.
        transform.DOKill();

        // Compute the target local Euler angles by adding rotationAngle around the local Z axis.
        Vector3 start = transform.localEulerAngles;
        Vector3 target = start + Vector3.forward * rotationAngle;

        // Tween the local rotation to the target over the configured duration using the chosen easing.
        // Use FastBeyond360 to allow smooth rotation even when angles exceed 360 degrees.
        transform.DOLocalRotate(target, duration, RotateMode.FastBeyond360)
                 .SetEase(ease);
    }
}
