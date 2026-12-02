using Unity.VisualScripting;
using UnityEngine;

public class TargetTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Projectile p = other.gameObject.GetComponentInParent<Projectile>();
        if (p)
        {
            Debug.Log("has hit :D");
            Destroy(p.gameObject);
            Destroy(gameObject);
        }
    }
}
