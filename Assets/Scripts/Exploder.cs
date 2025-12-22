using UnityEngine;

public class Exploder : MonoBehaviour
{
    [SerializeField] private float _minImpact = 0.01f;

    public void Explode(Vector3 position, float radius, float power)
    {
        Collider[] hits = Physics.OverlapSphere(position, radius);

        foreach(Collider hit in hits)
        {
            if(hit.transform.TryGetComponent<Rigidbody>(out Rigidbody hittedRigidbody))
            {
                Vector3 direction = hit.transform.position - position;
                float sqrDistance = direction.sqrMagnitude;
                float impactPower = power / sqrDistance ;

                if (impactPower > _minImpact)
                    hittedRigidbody.AddForce(direction * impactPower);
            }
        }
    }
}
