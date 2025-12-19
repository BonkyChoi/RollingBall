using System;
using Unity.VisualScripting;
using UnityEngine;

public class Ball : MonoBehaviour
{
    private Rigidbody rb;
    private Transform cam;
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private float movementForce;
    [SerializeField] private float jumpForce;
    [SerializeField]private float interactionRadius;
    [SerializeField]private float jumpImpulsePad;
    private bool isGrounded;
    private bool isInImpulsePad;
    private float hInput;
    private float vInput;
    private Vector3 interactionPoint;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        cam = Camera.main.transform;
        Cursor.lockState = CursorLockMode.Locked;
        
    }
    
    void Update()
    {
        hInput = Input.GetAxisRaw("Horizontal");
        vInput = Input.GetAxisRaw("Vertical");
        
        JumpMovement();
        Interactions();
    }

    private void JumpMovement()
    {
        if(Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            
            AudioManager.instance.PlaySFX(jumpSound);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
        else if (Input.GetKeyDown(KeyCode.Space) && isInImpulsePad)
        {
            AudioManager.instance.PlaySFX(jumpSound);
            rb.AddForce(Vector3.up * (jumpForce * jumpImpulsePad), ForceMode.Impulse);
            isInImpulsePad = false;
        }
    }

    private void Interactions()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            interactionPoint = transform.position + Vector3.forward * 0.2f;
            
            Collider[] results = Physics.OverlapSphere(interactionPoint, interactionRadius);
            
            if (results.Length > 0)
                foreach (Collider result in results)
                {
                    //pregunto uno por uno si alguno lleva consigo el script "boton"
                    if (result.gameObject.TryGetComponent(out Boton botonScript))
                    {
                        botonScript.OpenDoor();
                    }
                }
        }
    }

    //FixedUpdate en todas las fisicas acumulables/constantes
    private void FixedUpdate()
    {
        Vector3 camForward = cam.forward;
        Vector3 camRight = cam.right;

        
        camForward.y = 0f;
        camRight.y = 0f;

        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDir = camForward * vInput + camRight * hInput;

        rb.AddForce(moveDir * movementForce, ForceMode.Force);
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out GoldCube goldCube))
        {
            Destroy(other.gameObject);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(interactionPoint, interactionRadius);
    }

    private void OnCollisionEnter(Collision collision) //detecta el suelo para que no pueda saltar en el aire
    {
        if (collision.gameObject.CompareTag("Floor"))
        {
            isGrounded = true;
        }
        if (collision.gameObject.CompareTag("ImpulsePad"))
        {
            isInImpulsePad = true;
            isGrounded = false;
        }
    }
}
