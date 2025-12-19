using UnityEngine;

public class ZonaAire : MonoBehaviour
{
    [SerializeField] private float airStrengthX;
    [SerializeField] private float airStrengthY;
    [SerializeField] private float airStrengthZ;

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Rigidbody otherRB = other.GetComponent<Rigidbody>();

            Vector3 localForce = transform.right * airStrengthX + transform.up * airStrengthY + transform.forward * airStrengthZ;

            otherRB.AddForce(localForce, ForceMode.Force);
        }
    }
}


