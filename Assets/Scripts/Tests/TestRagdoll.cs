using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class TestRagdoll : MonoBehaviour
{
    public List<GameObject> dropTable;


    public float force = 5000;
    public RagdollManager rdMan;
    public void Update()
    {
        if (Keyboard.current[Key.R].wasPressedThisFrame)
        {
            rdMan.ToggleRagdoll();
        }

        if (Keyboard.current[Key.T].wasPressedThisFrame)
        {
            rdMan.Activate(Vector3.up * force);
        }

    }
}
