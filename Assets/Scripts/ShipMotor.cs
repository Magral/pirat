using UnityEngine;

public sealed class ShipMotor : MonoBehaviour
{
    [SerializeField, Min(0f)] private float topSpeed = 8f;
    [SerializeField, Min(0f)] private float acceleration = 5f;
    [SerializeField, Min(0f)] private float turnRate = 115f;
    [SerializeField, Min(0f)] private float drag = 6f;
    [SerializeField, Range(0, 3)] private int upgradeLevel;

    private float throttle;
    private float rudder;
    private float speed;
    private bool anchored;
    private Vector3 visualBase;

    public const int ObstacleLayer = 8;
    public float Speed => speed;
    public bool IsAnchored => anchored;

    public void SetUpgradeLevel(int value) => upgradeLevel = Mathf.Clamp(value, 0, 3);

    private void Awake() => visualBase = transform.position;

    public void SetInput(float throttleInput, float rudderInput)
    {
        throttle = Mathf.Clamp(throttleInput, -1f, 1f);
        rudder = Mathf.Clamp(rudderInput, -1f, 1f);
    }

    public void ToggleAnchor()
    {
        anchored = !anchored;
        if (anchored) speed = 0f;
    }

    private void Update()
    {
        float currentTopSpeed = topSpeed + upgradeLevel * 1.5f;
        float targetSpeed = anchored ? 0f : throttle * currentTopSpeed;
        float rate = Mathf.Abs(targetSpeed) > Mathf.Abs(speed) ? acceleration : drag;
        speed = Mathf.MoveTowards(speed, targetSpeed, rate * Time.deltaTime);

        float steeringFactor = anchored ? 0f : 1f;
        transform.Rotate(0f, rudder * turnRate * steeringFactor * Time.deltaTime, 0f, Space.World);
        Vector3 next = transform.position + transform.forward * (speed * Time.deltaTime);
        if (Mathf.Abs(next.x) > 30 || Mathf.Abs(next.z) > 30 ||
            Physics.CheckSphere(next, 1.5f, 1 << ObstacleLayer)) speed = 0;
        else transform.position = next;

        // Gentle bob and heel are visual only; the movement remains on a flat plane.
        float phase = Time.time * 1.8f + transform.position.x * 0.11f;
        transform.position = new Vector3(transform.position.x, visualBase.y + Mathf.Sin(phase) * 0.08f, transform.position.z);
        float heel = -rudder * Mathf.Clamp01(Mathf.Abs(speed) / currentTopSpeed) * 5f;
        transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, heel);
    }
}
