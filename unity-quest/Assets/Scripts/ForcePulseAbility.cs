using UnityEngine;

/// <summary>Short-range Force pulse that pushes nearby physics objects away from the player's aim.</summary>
public sealed class ForcePulseAbility : MonoBehaviour
{
    public Transform aimOrigin;
    public float radius = 4.5f;
    public float pushStrength = 7f;
    public float upwardLift = 1.2f;
    public float cooldownSeconds = 1.1f;
    public LayerMask affectedLayers = ~0;
    float nextUseTime;

    public void TriggerForce() { UseForce(); }

    public bool UseForce()
    {
        if (Time.time < nextUseTime) return false;
        nextUseTime = Time.time + cooldownSeconds;
        Vector3 origin = aimOrigin != null ? aimOrigin.position : transform.position;
        Vector3 direction = aimOrigin != null ? aimOrigin.forward : transform.forward;
        Collider[] hits = Physics.OverlapSphere(origin + direction * 1.3f, radius, affectedLayers, QueryTriggerInteraction.Ignore);
        var affected = new System.Collections.Generic.HashSet<Rigidbody>();
        foreach (var hit in hits)
        {
            Rigidbody body = hit.attachedRigidbody;
            if (body == null || body.isKinematic || !affected.Add(body)) continue;
            Vector3 away = body.worldCenterOfMass - origin;
            float distance = Mathf.Max(0.5f, away.magnitude);
            float falloff = 1f - Mathf.Clamp01(distance / radius);
            Vector3 impulse = (away.normalized + Vector3.up * upwardLift * 0.2f) * (pushStrength * falloff);
            body.AddForce(impulse, ForceMode.VelocityChange);
        }
        return true;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.25f, 0.75f, 1f, 0.25f);
        Vector3 origin = aimOrigin != null ? aimOrigin.position : transform.position;
        Gizmos.DrawWireSphere(origin, radius);
    }
}
