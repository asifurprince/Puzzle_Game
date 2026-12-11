using UnityEngine;

[ExecuteAlways, RequireComponent(typeof(Camera))]
public sealed class ChaseCamera : MonoBehaviour
{
    public PlayerController courier;
    private Vector3 focus;
    private Vector3 followVelocity;
    private float yaw;
    private float yawVelocity;
    private const float FollowDistance = 5.1f;
    private const float Height = 4.4f;

    private void OnEnable() => Frame();

    private void Start() => Frame();

    private void LateUpdate()
    {
        if (!Application.isPlaying || !courier) return;

        focus = Vector3.SmoothDamp(focus, courier.transform.position, ref followVelocity, .17f);
        yaw = Mathf.SmoothDampAngle(yaw, courier.model.eulerAngles.y, ref yawVelocity, .22f);
        PlaceCamera();
    }

    public void Frame()
    {
        var camera = GetComponent<Camera>();
        camera.orthographic = false;
        camera.fieldOfView = 51f;
        camera.rect = new Rect(0f, 0f, 1f, 1f);
        if (!courier || !courier.model) return;

        focus = courier.transform.position;
        yaw = courier.model.eulerAngles.y;
        followVelocity = Vector3.zero;
        yawVelocity = 0f;
        PlaceCamera();
    }

    private void PlaceCamera()
    {
        Vector3 forward = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
        Vector3 eye = focus - forward * FollowDistance + Vector3.up * Height;
        Vector3 target = focus + forward * 1.45f + Vector3.up * .88f;
        transform.SetPositionAndRotation(eye, Quaternion.LookRotation(target - eye, Vector3.up));
    }
}
