using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    public Rigidbody2D rb;
    public int maxspeed;
    public float accelTime; float accel;
    public float deccelTime; float decel;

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

    public bool isCharging = false;
    public bool ChargeTriggered;
    public float ChargeSpeed;
    public int ChargeDuration;

    public bool chargeReady;
    public float chargeCooldown;
    public SpriteRenderer chargeSignifier;

    public bool isDashing = false;
    public bool DashTriggered;
    public float DashSpeed;
    public int DashDuration;

    public float jumpHeldTime;
    public float JumpMax;
    public Slider JumpSlider;
    static public int wheelspinner;

    // Start is called before the first frame update
    void Start()
    {
        if (rb == null)
        {
            rb = GetComponentInChildren<Rigidbody2D>();
        }

        chargeSignifier.color = Color.white;
        accel = maxspeed / accelTime;
        decel = maxspeed / deccelTime;

        gravity = -3f * apexheight / (apexTime * apexTime);
        initialJumpVelocity = 2 * apexheight / apexTime;
        JumpSlider.value = 0f;
        JumpSlider.maxValue = JumpMax;
    }

    // Update is called once per frame
    void Update()
    {
        JumpSlider.value = jumpHeldTime;
        if (JumpSlider.value < JumpMax)
        {
            JumpSlider.maxValue = jumpHeldTime;
        }
        if (!isCharging)
        {
            if (Keyboard.current.leftArrowKey.isPressed)
            {
                playerinputDirection = -1;
                direction = true;
            }
            else if (Keyboard.current.rightArrowKey.isPressed)
            {
                playerinputDirection = 1;
                direction = false;
            }
            else
            {
                playerinputDirection = 0; //resets player input value
            }
        }
        if (Keyboard.current.spaceKey.wasPressedThisFrame && coyoteCounter > 0)
        {
            hasjumped = true;
        }


        if (Keyboard.current.xKey.wasPressedThisFrame && chargeReady)
        {
            isCharging = true;
            ChargeTriggered = true;
        }
        if (Keyboard.current.zKey.wasPressedThisFrame)
        {
            isDashing = !isDashing;
            DashTriggered = true;
        }
    }

    private void FixedUpdate()
    {
        if (Keyboard.current.downArrowKey.isPressed && jumpHeldTime < JumpMax)
        {
            jumpHeldTime += 2 * Time.deltaTime;
        }
        if (Keyboard.current.cKey.isPressed)
        {
            wheelspinner++;
            Debug.Log(wheelspinner + " spin value");
        }



        Vector2 newvelocity = rb.linearVelocity;
        Vector2 playerInput = new Vector2(playerinputDirection, 0); //using playerinputdirection to move left and right

        if (playerInput.x == 0) //if no left or rights are inputed
        {
            if (newvelocity.x != 0f)
            {
                newvelocity.x += Mathf.Sign(newvelocity.x) * decel * Time.deltaTime; //deceleration
            }
            rb.linearVelocity = newvelocity;
        }
        else if (rb.linearVelocity.x > -0.05f && rb.linearVelocity.x < 0.05f)
        {
            newvelocity.x = 0;
            rb.linearVelocity = new Vector2(newvelocity.x, rb.linearVelocity.y);
        }
        if (Mathf.Abs(newvelocity.x) > maxspeed) //speedCap
        {
            newvelocity.x = maxspeed * Mathf.Sign(newvelocity.x);
        }

        if (!isDashing && !isCharging)
        {
            newvelocity = MovementUpdate(playerInput, newvelocity);
        }

        if (ChargeTriggered)
        {
            newvelocity = Vector2.zero;
            rb.linearVelocity = newvelocity;
            StartCoroutine(charge(newvelocity, playerinputDirection));

            ChargeTriggered = false;
        }
        if (DashTriggered)
        {
            newvelocity = Vector2.zero;
            rb.linearVelocity = newvelocity;
            StartCoroutine(dash(newvelocity, playerinputDirection));

            DashTriggered = false;
        }

        if (!chargeReady)
        {
            chargeCooldown++;
            if (chargeCooldown >= ChargeDuration * 10)
            {
                chargeReady = true;
            }
            chargeSignifier.color = Color.black;
        }
        else
        {
            chargeSignifier.color = Color.white;
        }


        GetFacingDirection();
        IsGrounded();
        TerminalVelo();
        rb.linearVelocity = newvelocity;
    }



    Vector2 MovementUpdate(Vector2 playerInput, Vector2 newvelocity)
    {
        newvelocity.y += gravity * Time.fixedDeltaTime; //gravity
        if (playerInput.x != 0)
        {
            newvelocity.x += playerInput.x * accel * Time.deltaTime; //This allows for player movement
        }
        else
        {
            float changeInXVelocity = Mathf.Sign(newvelocity.x) * decel * Time.deltaTime; // this allows for decceleration
            //If the change would make the velocity switch directions, then stop
            if (Mathf.Abs(changeInXVelocity) > Mathf.Abs(newvelocity.x))
            {
                newvelocity.x = 0f;
            }
            else //Else, decelerate as normal
            {
                newvelocity.x -= changeInXVelocity;
            }
        }
        if (hasjumped) //has jump is a bool because the moveupdate is being called in a fixed update
        {
            newvelocity.y += initialJumpVelocity + jumpHeldTime;
            hasjumped = false;
            jumpHeldTime = 0;
        }
        return newvelocity;
    }
    IEnumerator charge(Vector2 newvelocity, float direction)
    {
        Debug.Log("charging");
        yield return new WaitForSecondsRealtime(0.01f);
        for (int i = 0; i < ChargeDuration; i++)
        {
            newvelocity.x += ChargeSpeed * direction;
            rb.linearVelocity = newvelocity;
            if (i == ChargeDuration - 1)
            {
                isCharging = false;
            }
            yield return new WaitForSecondsRealtime(0.1f);
        }
        Debug.Log("charging ends");
        chargeReady = false;
        chargeCooldown = 0f;
    }
    IEnumerator dash(Vector2 newvelocity, float direction)
    {
        Debug.Log("dashinging");
        yield return new WaitForSecondsRealtime(0.01f);
        for (int i = 0; i < DashDuration; i++)
        {
            newvelocity.x += DashSpeed * direction;
            rb.linearVelocity = newvelocity;
            if (i == DashDuration - 1)
            {
                isDashing = false;
            }
            yield return new WaitForSecondsRealtime(0.1f);
        }
    }


    public float maxFallingSpeed;
    void TerminalVelo()
    {
        if (rb.linearVelocityY < -maxFallingSpeed) //checks if velo goes over maxfallspeed
        {
            rb.linearVelocityY = -maxFallingSpeed;
        }
    }
    public bool IsWalking()
    {
        if (rb.linearVelocity.x != 0)
        {
            return true;
        }
        return false;
    }

    public float coyoteTime; public float coyoteCounter;
    public bool IsGrounded()
    {
        LayerMask mask = LayerMask.GetMask("ground");
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 0.9f, mask);
        if (hit.collider != null)
        {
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
        if (direction) //Direction is used to remember what was the last direction playerinput was going
        {
            return FacingDirection.left;
        }
        else
        {
            return FacingDirection.right;
        }
    }
}
