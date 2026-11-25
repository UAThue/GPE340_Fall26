using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RagdollManager : MonoBehaviour
{
    private Collider mainCollider;
    private List<Collider> subColliders;
    private Rigidbody mainRigidbody;
    private List<Rigidbody> subRigidbodies;
    private Animator animator;
    public bool isRagdoll;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Get the components
        animator = GetComponent<Animator>();

        mainRigidbody = GetComponent<Rigidbody>();  
        mainCollider = GetComponent<Collider>();

        subColliders = GetComponentsInChildren<Collider>().ToList<Collider>();
        subColliders.Remove(mainCollider);

        subRigidbodies = GetComponentsInChildren<Rigidbody>().ToList<Rigidbody>();
        subRigidbodies.Remove(mainRigidbody);

        // Apply the ragdoll state
        ApplyRagdoll();
    }

    public void ApplyRagdoll()
    {
        if (isRagdoll)
        {
            Activate();
        }
        else
        {
            Deactivate();
        }
    }

    public void ToggleRagdoll()
    {
        // Toggle the bool
        isRagdoll = !isRagdoll;

        // Apply the correct state
        ApplyRagdoll();
    }

    public void Activate(Vector3 pushForce)
    {
        Activate();
        subRigidbodies[0].AddForce(pushForce);        
    }

    public void Activate()
    {
        // Turn off the animator
        animator.enabled = false;
        // Turn off the main rigidbody (by setting it to isKinematic = true)
        mainRigidbody.isKinematic = true;
        // Turn off the main collider (by disabling the component)
        mainCollider.enabled = false;
        // Turn ON the subrigidbodies (setting isKinematic = false)
        foreach (Rigidbody rigidbody in subRigidbodies)
        {
            rigidbody.isKinematic = false;
        }
        // Turn ON the subColliders (by enabling the component)
        foreach (Collider collider in subColliders)
        {
            collider.enabled = true;
        }

        // Save our state in our bool
        isRagdoll = true;
    }

    public void Deactivate()
    {
        // Turn ON the animator
        animator.enabled = true;
        // Turn ON the main rigidbody
        mainRigidbody.isKinematic = false;
        // Turn ON the main collider
        mainCollider.enabled = true;
        // Turn OFF the subrigidbodies
        foreach (Rigidbody rigidbody in subRigidbodies)
        {
            rigidbody.isKinematic = true;
        }
        // Turn OFF the subColliders
        foreach (Collider collider in subColliders)
        {
            collider.enabled = false;
        }

        // Save our state in our bool
        isRagdoll = false;
    }
}
