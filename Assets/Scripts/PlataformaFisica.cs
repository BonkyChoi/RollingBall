using UnityEngine;

public class PlataformaFisica : MonoBehaviour
{
    [SerializeField] private float speed = 0.5f;
    [SerializeField] private Vector3 movementDirection;
    [SerializeField] private float timeGoAndBack;
    private float timer;
    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearVelocity = movementDirection.normalized * speed;
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
    }

    private void Movement()
    {
        timer += Time.deltaTime;
        if (timer >= timeGoAndBack)
        {
            movementDirection *= -1f;
            rb.linearVelocity = movementDirection.normalized * speed;
            timer = 0;
        }
    }
}
