using UnityEngine;

public class BoostPad : MonoBehaviour
{
    [Header("Boost Settings")]
    public float boostForce = 2500f; // Kekuatan dorongan

    private void OnTriggerEnter(Collider other)
    {
        // Cek jika yang melindas adalah mobil
        if (other.CompareTag("Player") || other.GetComponentInParent<CarTestController>() != null)
        {
            Rigidbody carRb = other.GetComponentInParent<Rigidbody>();
            if (carRb != null)
            {
                // Tambahkan dorongan instan searah laju mobil
                carRb.AddForce(carRb.transform.forward * boostForce, ForceMode.Impulse);
            }
        }
    }
}