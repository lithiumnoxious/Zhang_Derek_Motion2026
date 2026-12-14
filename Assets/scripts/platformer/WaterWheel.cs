using UnityEngine;

public class WaterWheel : MonoBehaviour
{
    public Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
        }
        rb.bodyType = RigidbodyType2D.Kinematic;
    }
    private void FixedUpdate()
    {
        rb.angularVelocity = -360 - (PlayerController.wheelspinner * 10);

    }
}
