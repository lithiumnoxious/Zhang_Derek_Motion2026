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
        { //Makes sure the rigidbody of the player is actually in script
            rb = GetComponentInChildren<Rigidbody2D>();
        }

        accel = maxspeed / accelTime; //setting up the acceleration
        decel = maxspeed / deccelTime; //setting up the deceleration

        gravity = -3f * apexheight / (apexTime * apexTime); //Gravity is setup here, it's heavier than the example
        initialJumpVelocity = 2 * apexheight / apexTime; //Jump is setup here

        chargeSignifier.color = Color.white; //Make sure the colour is at its default

        JumpSlider.value = 0f; //Make sure the slider value is at 0
        JumpSlider.maxValue = JumpMax; //Make sure the slider max value is at the assigned max value
    }

    // Update is called once per frame
    void Update()
    {
        if (!isCharging)//while the player is not charging, the player is not able to make additional inputs
        {
            if (Keyboard.current.leftArrowKey.isPressed)
            {
                playerinputDirection = -1; //sets the direction player is moving and facing individually.
                direction = true; //Direction is set separately be so when playerinput is reset the direction stays where it was.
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
        { //Player can only jump when coyoteCounter is still above 0
            hasjumped = true;
        }

        if (Keyboard.current.xKey.wasPressedThisFrame && chargeReady)
        { //When pressed and when charge is ready, ischarging is true and chargeTrigger is true
            isCharging = true;
            ChargeTriggered = true;
        }

        //Dash is here because it was really simular to the Charge
        //So I decided to code it in aswell
        if (Keyboard.current.zKey.wasPressedThisFrame)
        {
            isDashing = !isDashing;
            DashTriggered = true;
        }
    }

    private void FixedUpdate()
    {
        JumpSlider.value = jumpHeldTime; //the value of the slider changes here.
        if (JumpSlider.value > JumpMax) //if the slider value is more than it's max value
        {
            jumpHeldTime = JumpSlider.maxValue; //the slider value is locked to the max value
        }
        if (Keyboard.current.downArrowKey.isPressed)
        {
            jumpHeldTime += 2 * Time.deltaTime; 
        }

        if (Keyboard.current.cKey.isPressed)
        {
            wheelspinner++; //wheelspinner is a static variable, so the waterwheel script will spin faster
            Debug.Log(wheelspinner + " spin value"); //Speaks the value of the waterwheel since it can't be seen in the inspector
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

        if (!isDashing && !isCharging) //while not Dashing and not Charging
        {//meaning if either one is true the movementupdate will not be active
            newvelocity = MovementUpdate(playerInput, newvelocity);
        }

        if (ChargeTriggered)//when charge is triggered
        {
            StartCoroutine(charge(playerinputDirection));//starts the coroutine
            //locks in the playerinput so player can not change direction midway through
            ChargeTriggered = false; //chargetriggered is turned off here, so the coroutine does not trigger again
        }
        if (DashTriggered)
        { //simular to the chargetriggered, just not as cleaned up
            newvelocity = Vector2.zero; 
            rb.linearVelocity = newvelocity;
            StartCoroutine(dash(newvelocity, playerinputDirection));
            DashTriggered = false;
        }

        if (!chargeReady) //when charging runs out
        {
            chargeCooldown++; //cooldown timer goes up
            if (chargeCooldown >= ChargeDuration * 10)//if chargecooldown hits the charge duration
            { //Chargeduration * 10 because the cooldown would have been too short otherwise
                chargeReady = true; //charge is off cooldown
            }
            chargeSignifier.color = Color.black; //colour changes to show its on cooldown
        }
        else
        {
            chargeSignifier.color = Color.white; //back to normal when off cooldown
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
            newvelocity.y += initialJumpVelocity + jumpHeldTime; //jump adds the intital velocity + the additional jump value
            hasjumped = false; //set to false to stop double jumps
            jumpHeldTime = 0; //resets the jumpvalue
        }
        return newvelocity;
    }

    IEnumerator charge(float direction)
    {
        Debug.Log("charging"); //speaks when coroutine starts
        yield return new WaitForSecondsRealtime(0.01f); //very short delay before loop starts
        Vector2 newvelocity = new Vector2(); //basically resets the velcity of the player
        for (int i = 0; i < ChargeDuration; i++) //until i is over chargeduration
        {
            newvelocity.x += ChargeSpeed * direction; //player moves in the direction they are facing
            rb.linearVelocity = newvelocity; 
            yield return new WaitForSecondsRealtime(0.1f);
            // short delay so the player does not immediately run through the loop
        }
        Debug.Log("charging ends"); // speaks when charge ends
        isCharging = false; // lets the player move again
        chargeReady = false; // charge is on cooldown
        chargeCooldown = 0f; //cooldown is set to 0
    }
    IEnumerator dash(Vector2 newvelocity, float direction)
    { //mostly simular to the charge, this was just the first variation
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
