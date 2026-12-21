using UnityEngine;

public sealed class IsometricFollowCamera : MonoBehaviour
{
    [SerializeField] private float distance = 15f;
    [SerializeField] private float height = 13f;
    [SerializeField] private float followSharpness = 5f;
    private Transform target;

    public void SetTarget(Transform value) => target = value;

    private void LateUpdate()
    {
        if (target == null) return;
        Vector3 desired = target.position - target.forward * distance + Vector3.up * height;
        float blend = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, desired, blend);
        transform.rotation = Quaternion.LookRotation(target.position + Vector3.up * 0.4f - transform.position, Vector3.up);
    }
}
