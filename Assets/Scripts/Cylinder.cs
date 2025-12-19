using UnityEngine;

public class Cylinder : MonoBehaviour
{
    [SerializeField] private float rotationForce;
    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.AddTorque(new Vector3(0, 1, 0) * rotationForce,  ForceMode.VelocityChange);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
