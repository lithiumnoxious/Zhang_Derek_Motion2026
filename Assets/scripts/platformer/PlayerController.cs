using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public Rigidbody2D rb;
    public int maxspeed;
    public float accelTime;
    public float accel;
    float decel;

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

    enum movestate
    {
        idle, move, walk, jump
    }
    //movestate Currentmovestate = movestate.idle;
    bool isdashing;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponentInChildren<Rigidbody2D>();
        accel = maxspeed / accelTime;
        decel = maxspeed / accelTime;


        gravity = -3f * apexheight / (apexTime * apexTime);
        initialJumpVelocity = 2 * apexheight / apexTime;
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            playerinputDirection = 1;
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

        if (Keyboard.current.xKey.wasPressedThisFrame)
        {
            isdashing = !isdashing;
            dashtriggered = true;
        }



    }

    private void FixedUpdate()
    {
        Vector2 newvelocity = rb.linearVelocity;
        Vector2 playerInput = new Vector2(playerinputDirection, 0); //using playerinputdirection to move left and right

        //deceleration
        if (playerInput.x == 0) //if no left or rights are inputed
        {
            if (newvelocity.x != 0f)
            {
                newvelocity.x += Mathf.Sign(newvelocity.x) * decel * Time.deltaTime;
            }
            rb.linearVelocity = newvelocity;
        }
        else if (rb.linearVelocity.x > -0.05f && rb.linearVelocity.x < 0.05f)
        {
            newvelocity.x = 0;
            rb.linearVelocity = new Vector2(newvelocity.x, rb.linearVelocity.y);
        }

        if (Mathf.Abs(newvelocity.x) > maxspeed)
        {
            newvelocity.x = maxspeed * Mathf.Sign(newvelocity.x);
        }


        rb.linearVelocity = newvelocity;

        MovementUpdate(playerInput);
        GetFacingDirection();
        IsGrounded();
        //MovementUpdatee(playerInput);

    }


    public float maxFallingSpeed;
    void TerminalVelo()
    {
        if (rb.linearVelocityY < -maxFallingSpeed) //checks if velo goes over maxfallspeed
        {
            rb.linearVelocityY = -maxFallingSpeed;
        }
    }
    public bool dashtriggered;

    void MovementUpdate(Vector2 playerInput)
    {
        Vector2 newvelocity = rb.linearVelocity;

        newvelocity.y += gravity * Time.fixedDeltaTime;

        if (!isdashing)
        {
            newvelocity = WalkUpdate(playerInput, newvelocity);
        }
        if (isdashing)
        {
            if (dashtriggered)
            {
                    newvelocity.x -= dashspeed * playerinputDirection;

                dashtriggered = false;
            }
            timedashing += Time.deltaTime;
            if (timedashing >= dashduration)
            {
                isdashing = false;
            }
        }


        rb.linearVelocity = newvelocity;
    }



    //void MovementUpdatee(Vector2 playerInput)
    //{
    //    Vector2 currentVelocity = rb.linearVelocity;

    //    //If we are not dashing, then apply input related stuff as normal (for horizontal motion)
    //    currentVelocity = WalkUpdate(playerInput, currentVelocity);

    //    rb.linearVelocity = currentVelocity;
    //}

    Vector2 WalkUpdate(Vector2 playerInput, Vector2 newvelocity)
    {
        if (playerInput.x != 0)
        {
            newvelocity.x -= playerInput.x * accel * Time.deltaTime;
        }
        else
        {
            //Player is not pressing keys, so we are decelerating
            float changeInXVelocity = Mathf.Sign(newvelocity.x) * decel * Time.deltaTime;

            //If the change would make the velocity switch directions, then stop
            if (Mathf.Abs(changeInXVelocity) > Mathf.Abs(newvelocity.x))
            {
                newvelocity.x = 0f;
            }
            //Else, decelerate as normal
            else
            {
                newvelocity.x -= changeInXVelocity;
            }
        }

        if (Mathf.Abs(newvelocity.x) > maxspeed)
        {
            newvelocity.x = maxspeed * Mathf.Sign(newvelocity.x);

            //Mathf.Clamp(-maxSpeed, maxSpeed, );
        }
        if (hasjumped) //has jump is a bool because the moveupdate is being called in a fixed update
        {
            newvelocity.y += initialJumpVelocity;
            hasjumped = false;
        }

        if (isdashing)
        {
            Debug.Log("isdashing" + isdashing);
            isdashing = false;
        }

        return newvelocity;
    }

    public float dashspeed;
    public float dashduration;
    float timedashing;



    
    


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
    public LayerMask misk;
    public bool IsGrounded()
    {
        LayerMask mask = LayerMask.GetMask("ground");
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 0.9f, mask);
        //ray that shoots down for 0.9f until it hits the ground mask
        //mask is here because it will hit player collider otherwise.

        if (hit.collider != null)
        {
            //Debug.Log("Hit");

            coyoteCounter = coyoteTime; // resets the counter
            return true;
        }
        else
        {
            if (coyoteCounter > 0) //when not hiting  a collider the timer will drop down to 0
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
