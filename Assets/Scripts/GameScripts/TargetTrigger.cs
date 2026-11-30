using Unity.VisualScripting;
using UnityEngine;

public class TargetTrigger : MonoBehaviour
{
    public float destroyDelay = 0.25f;
    private void OnTriggerEnter(Collider other)
    {
        Projectile p = other.gameObject.GetComponentInParent<Projectile>();
        if(p)
        {
            Debug.Log("has hit :D");
            Destroy(p.gameObject, destroyDelay);
        }
    }
}
