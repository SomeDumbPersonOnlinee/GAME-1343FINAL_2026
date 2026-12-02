//using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Projectile : MonoBehaviour
{
    public int Speed = 5;
    public bool FacingTarget = false;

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
        PerformTheRaycast();
        DrawDebugLine();
        updateGMValues();
    }

    public void PerformTheRaycast()
    {
        RaycastHit hit;
        bool hasHit = Physics.Raycast(projectileTrans.position, projectileTrans.forward, out hit, rayDistance);
        bool hitVeryClose = Physics.Raycast(projectileTrans.position, projectileTrans.forward, out hit, rayDistance - 45);

        //For Target
        if (hasHit)
        {
            TargetTrigger tt = hit.collider.gameObject.GetComponentInParent<TargetTrigger>();
            if(tt)
            {
                Debug.Log("Raycast has hit target, POSE NOW!");
                FacingTarget = true;
            }
            else
            {
                FacingTarget = false;
            }
        }

        //For Rico
        if (hitVeryClose)
        {
            //Hitting in time

            //Failing to hit in time
        }
    }
    
    //Inputs and numbers
    public void GetInput()
    {
        Keyboard kb = Keyboard.current;

        pose = kb.tKey.wasPressedThisFrame;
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

    public void StrikeApose()
    {
        TotalPoints += 10;
        Debug.Log("Posed. Score should be = " + TotalPoints);
    }

    //Projectile goes boom
    public void DestroyProjectile()
    {
        Destroy(gameObject);
    }
}
