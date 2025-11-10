using UnityEngine;
using UnityEngine.InputSystem; // 1. ADD THIS NAMESPACE

public class player_script : MonoBehaviour
{
    public Animator animator;
    public Rigidbody2D rb;
    public float jumpheight = 5f;
    public bool isGround = true;

    private float movement;
    public float movespeed = 5f;
    private bool facingRight = true;

    
    void Start()
    {
        
    }

    // Update is now only for visuals (flipping, animations)
    void Update()
    {
        // --- FLIPPING LOGIC (Stays the same) ---
        if(movement < 0f && facingRight){
            transform.eulerAngles = new Vector3(0f , -180f , 0f);
            facingRight = false;
        }
        else if(movement > 0f && facingRight == false){
            transform.eulerAngles = new Vector3(0f , 0f , 0f);     
            facingRight = true;
        }

        // --- ANIMATION LOGIC (Stays the same) ---
        // (I slightly improved your 'else if' to a simple 'else' 
        //  so the animation stops correctly)
        if (Mathf.Abs(movement) > .1f)
        {
            animator.SetFloat("Run", 1f);
        }
        else
        {
            animator.SetFloat("Run", 0f);
        }
        
        // --- ALL OLD INPUT LOGIC IS REMOVED FROM UPDATE ---
    }

    private void FixedUpdate(){
        // Physics movement stays in FixedUpdate. It uses the 'movement'
        // variable that OnMove() now sets.
        transform.position += new Vector3(movement, 0f, 0f) * Time.fixedDeltaTime * movespeed;
    }

    void jump(){
        rb.AddForce(new Vector2(0f, jumpheight), ForceMode2D.Impulse);
    }

    private void OnCollisionEnter2D(Collision2D collision){
        if(collision.gameObject.tag == "Ground"){
            isGround = true;
            animator.SetBool("Jump", false);
        }
    }

    // ===================================================================
    // 2. NEW INPUT SYSTEM FUNCTIONS
    // These are called by the "PlayerInput" component.
    // ===================================================================

    /// <summary>
    /// This function is called by the PlayerInput component when the "Move"
    /// action is performed.
    /// </summary>
    public void OnMove(InputValue value)
    {
        // We get the 1D axis value (from A/D keys or a joystick)
        movement = value.Get<float>();
    }

    /// <summary>
    /// This function is called by the PlayerInput component when the "Jump"
    /// action is performed.
    /// </summary>
    public void OnJump()
    {
        // We only do the jump logic if we're on the ground
        if (isGround == true)
        {
            jump();
            isGround = false;
            animator.SetBool("Jump", true);
        }
    }

    /// <summary>
    /// This function is called by the PlayerInput component when the "Attack"
    /// action is performed.
    /// </summary>
    public void OnAttack()
    {
        // We just trigger the animation
        animator.SetTrigger("Attack");
    }
}