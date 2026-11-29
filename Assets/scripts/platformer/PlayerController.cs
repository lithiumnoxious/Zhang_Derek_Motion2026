using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public Rigidbody2D rb;
    public int maxspeed;
    public float accelTime;
    public float accel;
    public float playerinputDirection;

    public bool hasjumped;
    bool direction;
    float gravity;
    float initialJumpVelocity;
    public float apexTime;
    public float apexheight;


    


    public enum FacingDirection
    {
        left, right
    }


    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponentInChildren<Rigidbody2D>();
        accel = maxspeed / accelTime;
        

        gravity = -3f * apexheight / (apexTime * apexTime);
        initialJumpVelocity = 2 * apexheight / apexTime;
    }

    // Update is called once per frame
    void Update()
    {
        //The input from the player needs to be determined and then passed in the to the MovementUpdate which should
        //manage the actual movement of the character.

        //Vector2 playerInput = new Vector2();
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            //playerInput.x += 1f; //was here before the jumping was implemented.
            //playerinputDirection = playerInput.x; //playerinputDirection was placed here so it does not get overwritten

            //instead of getting player control into fixed update, I just used playerinputdirection instead of player input.
            playerinputDirection = 1;
            //direction is used to remember where the player is facing.
            //placed here or else it might get overwritten.
            direction = true;
        }
        else if (Keyboard.current.rightArrowKey.isPressed)
        {
            playerinputDirection = -1;
            direction = false;
        }
        else
        {
            playerinputDirection = 0; //resets player input value
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame && coyoteCounter > 0)
        {
            hasjumped = true;
        }
        TerminalVelo();
    }

    private void FixedUpdate()
    {
        Vector2 newvelocity = rb.linearVelocity;
        Vector2 playerInput = new Vector2(playerinputDirection, 0); //using playerinputdirection to move left and right

        //deceleration
        if (playerInput.x == 0) //if no left or rights are inputed
        {
            if (newvelocity.x != 0f) //if velo is not 0
            {
                //newvelocity = new Vector2(newvelocity.x * 0.9f, newvelocity.y);
                //that feels nice but now let's try and use the already established variables

                newvelocity.x *= 1 - accelTime / maxspeed;
                //cleaner version,                                   
                //acceltime / maxspeed would equal 0.1, minus 1 equal 0.9, which is a good value for deceleration.
                //I do feel like this could be skipped and just keep 0.9f, as deceleration should not be changed all to often.
            }
            rb.linearVelocity = newvelocity;
        }
        if (rb.linearVelocity.x > -0.05f && rb.linearVelocity.x < 0.05f)
        {
            newvelocity.x = 0;
            rb.linearVelocity = new Vector2(newvelocity.x, rb.linearVelocity.y);
        }

        rb.linearVelocity = newvelocity;

        MovementUpdate(playerInput);
        GetFacingDirection();
        IsGrounded();

        

    }
    public float maxFallingSpeed;
    void TerminalVelo() //task 2
    {
        if (rb.linearVelocityY < -maxFallingSpeed) //checks if velo goes over maxfallspeed
        {
            //Debug.Log(rb.linearVelocityY); Here to tell me what the linear velo actually is
            rb.linearVelocityY = -maxFallingSpeed; //this is what locks the following
        }
    }

    void MovementUpdate(Vector2 playerInput)
    {
        Vector2 newvelocity = rb.linearVelocity;

        if (playerInput.x != 0f) //movement from class
        {
            newvelocity += playerInput.x * Vector2.left * accel * Time.deltaTime;
            //newvelocity += playerInput * accel * Time.deltaTime;
        }

        if (hasjumped) //has jump is a bool because the moveupdate is being called in a fixed update
        {               //Meaning if player pressed space when the fixed update is out of sync then the jump input will be lost
                        //by having it as a bool, it remember the character needs to jump.
            newvelocity.y += initialJumpVelocity;
            hasjumped = false;
        }

        newvelocity.y += gravity * Time.fixedDeltaTime;
        rb.linearVelocity = newvelocity;
    }

    public bool IsWalking()
    {
        if (rb.linearVelocity.x != 0)
        {
            return true;
        }
        

        return false;
    }

    public float coyoteTime;
    public float coyoteCounter;

    public bool IsGrounded()
    {
        LayerMask mask = LayerMask.GetMask("ground");
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 0.9f, mask);
        //ray that shoots down for 0.9f until it hits the ground mask
        //mask is here because it will hit player collider otherwise.

        //if (hit.collider != null) //here to tell me if the ground was hit or not
        //{
        //    Debug.Log("Hit");
        //}
        if (hit.collider != null)
        {
            coyoteCounter = coyoteTime;
            return true;
        }
        else
        {
            if (coyoteCounter > 0)
            {
                coyoteCounter -= Time.deltaTime;
            }


            return false;
        }
    }

    public FacingDirection GetFacingDirection()
    {
        //Direction is used to remember what was the last direction playerinput was going
        if (direction)
        {
            return FacingDirection.left;
        }
        else
        {
            return FacingDirection.right;
        }
    }
    

    //IEnumerator CoyoteTime()
    //{
    //    CoyotTime = true;
    //    yield return new WaitForSeconds(2f);
    //    // Code runs after 2 seconds
    //    Debug.Log("CoyoteTime exited!");
    //    CoyotTime = false;
    //}
}
