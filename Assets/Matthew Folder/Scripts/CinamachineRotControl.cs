using UnityEngine;
using Unity.Cinemachine;

[SaveDuringPlay]
[ExecuteAlways]
[AddComponentMenu("")] // Hides it from the standard Add Component menu; use the Cinemachine Extensions dropdown instead
public class ClampCinemachineRotation2D : CinemachineExtension
{
    [Tooltip("Minimum Z-axis rotation in degrees (-180 to 180)")]
    public float minZAngle = -30f;

    [Tooltip("Maximum Z-axis rotation in degrees (-180 to 180)")]
    public float maxZAngle = 30f;

    protected override void PostPipelineStageCallback(
        CinemachineVirtualCameraBase vcam,
        CinemachineCore.Stage stage,
        ref CameraState state,
        float deltaTime)
    {
        // Run after the Aim stage (or Body stage if Aim is set to None)
        if (stage == CinemachineCore.Stage.Aim)
        {
            Vector3 euler = state.RawOrientation.eulerAngles;

            // Convert Unity's 0-360 angle format to -180 to 180 so Mathf.Clamp works properly
            if (euler.z > 180f)
            {
                euler.z -= 360f;
            }

            euler.z = Mathf.Clamp(euler.z, minZAngle, maxZAngle);

            // Apply the clamped rotation back to the Cinemachine state
            state.RawOrientation = Quaternion.Euler(euler);
        }
    }
}
