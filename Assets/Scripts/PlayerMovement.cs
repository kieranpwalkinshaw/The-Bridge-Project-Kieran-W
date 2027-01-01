using NUnit.Framework.Constraints;
using UnityEditor.Media;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    //create variable for player movement speed
    public float moveSpeed;

    //create a variable for the player height
    public float playerHeight;

    //create a layer mask to determine what is considered ground for the player
    public LayerMask whatIsGround;

    //create a variable to check if the player is grounded
    bool grounded;

    //create a variable for ground drag to slow down the player when they are on the ground
    public float groundDrag;

    //create variables for jump force, jump cooldown, and an air multiplier to control the player's jump behavior. Also a variable for the player being ready to jump
    public float jumpForce;
    public float jumpCooldown;
    public float airMultiplier;
    bool readyToJump;

    //create a variable for the jump key, defaulting to the space bar
    public KeyCode jumpKey = KeyCode.Space;

    //create variable for player orientation
    public Transform orientation;

    //create variable for horizontal and vertical movement input
    float horizontalInput;
    float verticalInput;

    //create variable for current horizontal and vertical movement input, along with lerpspeed (lerp is the drifting that happens when you stop moving in a direction)
    float currentHorizontalInput;
    float currentVerticalInput;
    float lerpSpeed = 100f;

    //create vector3 for movement direction
    Vector3 moveDirection;

    //create variable for rigidbody
    Rigidbody rb;

    private void Start()
    {
        readyToJump = true;
        //get the rigidbody component and freeze rotation to prevent player from tipping over
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    private void Update()
    {
        //check if the player is grounded by casting a ray downwards from the player's position and checking if it hits the ground layermask
        grounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.3f, whatIsGround);
        
        //call the MyInput function to get the player axis input
        MyInput();
        //call the SpeedControl function to limit the player's speed
        SpeedControl();

        if (grounded) //if the player is grounded, apply ground drag to slow down the player, else remove it
        {
            rb.linearDamping = groundDrag;
        }
        else
        {
            rb.linearDamping = 0;
        }
    }

    private void FixedUpdate()
    {
        //call the MovePlayer function to move the player based on the input
        MovePlayer();
    }

    private void MyInput()
    {
        //get the horizontal and vertical input from the player
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        //lerp the current horizontal and vertical input to the new input values based on the lerp speed and delta time to make the character drift smoothly when the player stops moving
        currentHorizontalInput = Mathf.Lerp(currentHorizontalInput, horizontalInput, Time.deltaTime * lerpSpeed);
        currentVerticalInput = Mathf.Lerp(currentVerticalInput, verticalInput, Time.deltaTime * lerpSpeed);

        if (Input.GetKey(jumpKey) && readyToJump && grounded) // if the player is on the ground and ready to jump (off cooldown)
        {
            readyToJump = false;  // set readyToJump to false
            Jump(); //make the player jump
            Invoke(nameof(ResetJump), jumpCooldown); //call the ResetJump function after the jump cooldown
        }
    }

    private void MovePlayer()
    {
        //calculate the movement direction based on the player orientation and input
        moveDirection = orientation.forward * currentVerticalInput + orientation.right * currentHorizontalInput;
        if (grounded)
        {
            //apply a force to the player body in the movement direction * speed * 10, using ForceMode.Force to make the movement smooth and responsive
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f, ForceMode.Force);
        }
        else if (!grounded)
        {
            //apply the force again but * the air multiplier to make air speed feel slower and more floaty
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f * airMultiplier, ForceMode.Force);
        }
    }

    private void SpeedControl()
    {
        // get the player's velocity in the x and z axis
        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        if (flatVel.magnitude > moveSpeed) //if the player's velocity is greater than the move speed, set it to the move speed
        {
            Vector3 limitedVel = flatVel.normalized * moveSpeed;
            rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
        }
    }

    private void Jump()
    {
        //reset the y velocity to 0 before jumping to prevent inconnsistent jump heights
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        //apply a force to the player body upward * jump force, using ForceMode.Impulse to make the jump fast and responsive
        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
    }

    private void ResetJump()
    {
        readyToJump = true;
    }
}
