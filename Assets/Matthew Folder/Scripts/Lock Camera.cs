using Unity.Cinemachine;
using UnityEngine;

public class LockCamera : CinemachineExtension
{
    public float xPos;
    protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
    {
        if (enabled && stage == CinemachineCore.Stage.Finalize)
        {
            Vector3 pos = state.GetCorrectedPosition();
            pos.x = xPos;
            state.RawPosition = pos;
            state.PositionCorrection = Vector3.zero;
        }
    }
}
