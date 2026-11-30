//using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Projectile : MonoBehaviour
{
    public int Speed = 5;
    public bool FacingTarget = false;
    public GameObject gameTarget;

    public int combos = 0;
    public int TotalPoints = 0;

    public Transform projectileTrans;
    public float rayDistance = 50f;
    public Color rayColor = Color.yellow;

    bool pose = false;

    Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody>();
        rb.linearVelocity = gameObject.transform.forward * Speed;
    }

    void Update()
    {
        GetInput();
        if (FacingTarget)
        {
            if (pose)
            {
                StrikeApose();
            }
        }
        DrawDebugLine();
        performRaycast();
        updateGMValues();
    }


    //Inputs and numbers
    public void GetInput()
    {
        Keyboard kb = Keyboard.current;

        pose = kb.spaceKey.wasPressedThisFrame;
    }
    public void updateGMValues()
    {
        GameManager.instance.getProjectileValues(TotalPoints, Speed, combos);
    }

    public void DrawDebugLine()
    {
        Vector3 originPoint = projectileTrans.transform.position;
        Vector3 destinationPoint = (gameObject.transform.forward * rayDistance);

        Debug.DrawRay(originPoint, destinationPoint, rayColor);
    }

    public void performRaycast()
    {
        RaycastHit hit;
        bool hasHit = Physics.Raycast(projectileTrans.position, projectileTrans.transform.position, out hit, rayDistance);

        if (hasHit)
        {
            Debug.Log("Projectile is going towards " + hit.collider.gameObject.name);

            TargetTrigger tt = hit.collider.gameObject.GetComponentInParent<TargetTrigger>();
            if (tt)
            {
                Debug.Log("THE TARGET, POSE NOW");
                FacingTarget = true;
            }

        }
    }

    public void StrikeApose()
    {
        Debug.Log("Posed. Score should be = " + TotalPoints);
        TotalPoints += 10;
    }

    //Projectile goes boom
    public void DestroyProjectile()
    {
        Destroy(gameObject);
    }
}
