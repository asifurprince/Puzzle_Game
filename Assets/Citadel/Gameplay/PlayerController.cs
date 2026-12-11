using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public sealed class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5.6f;
    public float turnSpeed = 170f;
    public Transform model;
    public bool motionEnabled = true;
#if DEVELOPMENT_BUILD || UNITY_EDITOR
    public Vector3? testMovement;
    public Vector2? testSteering;
#endif
    private Rigidbody body;
    private Vector3 movement;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.useGravity = false;
        body.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotation;
    }

    private void Update()
    {
        if (!motionEnabled)
        {
            movement = Vector3.zero;
            return;
        }

#if DEVELOPMENT_BUILD || UNITY_EDITOR
        if (testSteering is Vector2 steering)
        {
            Steer(steering.x, steering.y);
            return;
        }
        if (testMovement is Vector3 scripted)
        {
            movement = Vector3.ClampMagnitude(scripted, 1f);
            if (movement.sqrMagnitude > .02f)
                model.rotation = Quaternion.RotateTowards(model.rotation, Quaternion.LookRotation(movement), 880f * Time.deltaTime);
            return;
        }
#endif
        float turn = (Held(KeyCode.D, KeyCode.RightArrow) ? 1f : 0f)
                     - (Held(KeyCode.A, KeyCode.LeftArrow) ? 1f : 0f);
        float travel = (Held(KeyCode.W, KeyCode.UpArrow) ? 1f : 0f)
                       - (Held(KeyCode.S, KeyCode.DownArrow) ? 1f : 0f);
        Steer(turn, travel);
    }

    private void Steer(float turn, float travel)
    {
        model.Rotate(Vector3.up, turn * turnSpeed * Time.deltaTime, Space.World);
        movement = model.forward * (travel < 0f ? travel * .7f : travel);
    }

    private static bool Held(KeyCode first, KeyCode second) => Input.GetKey(first) || Input.GetKey(second);

    private void FixedUpdate() => body.linearVelocity = motionEnabled ? movement * moveSpeed : Vector3.zero;
}
