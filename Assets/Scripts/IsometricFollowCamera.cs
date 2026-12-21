using UnityEngine;

public sealed class IsometricFollowCamera : MonoBehaviour
{
    [SerializeField] private float distance = 15f;
    [SerializeField] private float height = 13f;
    [SerializeField] private float followSharpness = 5f;
    private Transform target;

    public void SetTarget(Transform value)
    {
        target = value;
        transform.position = target.position - new Vector3(.6f, 0, .8f) * distance + Vector3.up * height;
    }

    private void LateUpdate()
    {
        if (target == null) return;
        Vector3 desired = target.position - new Vector3(.6f, 0, .8f) * distance + Vector3.up * height;
        float blend = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, desired, blend);
        transform.rotation = Quaternion.LookRotation(new Vector3(.6f * distance, -height, .8f * distance));
    }
}
