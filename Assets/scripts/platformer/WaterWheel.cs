using UnityEngine;

public class WaterWheel : MonoBehaviour
{
    public Rigidbody2D rb;
    public int baseSpeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
        }
        rb.bodyType = RigidbodyType2D.Kinematic;
        //body type kinematic, so it can still move but not be moved by player
    }
    private void FixedUpdate()
    {
        rb.angularVelocity = -baseSpeed - (PlayerController.wheelspinner * 10);
        //values are negative so it rotates in a clockwise direction
    }
}
