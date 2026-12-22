
using UnityEngine;

public class Player : MonoBehaviour
{
   public float speed = 7f;
   public float jump = 13f;
   public bool reverse = false;

public float fallSpeed = 2.6f;
public float shortjumpcut = 2.2f;
public float maxfall = -24f;

   public Transform groundCheck;
   public float checkRadius = 0.15f;
   public LayerMask groundLayer;

   private Rigidbody2D rb;
   private float moveX;
   private bool onGround;
   private bool jumpHeld;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
         moveX = 0f;

         if(Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
         moveX = -1f;


        if(Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        moveX = 1f;

        if(reverse)
    
            moveX = -moveX;

            if(groundCheck != null) 

        onGround = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);

        bool jumpPressed = 

        Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow);

jumpHeld = 
Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
        if(jumpPressed && onGround)
        {
            Jump();
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveX * speed, rb.linearVelocity.y);

        if(rb.linearVelocity.y < 0f)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallSpeed - 1f) * Time.fixedDeltaTime;
        }
        
       else if(rb.linearVelocity.y > 0f && !jumpHeld)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (shortjumpcut - 1f) * Time.fixedDeltaTime;}

            if(rb.linearVelocity.y < maxfall)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, maxfall);
        }
    }
    

    
    void Jump()
    {
        
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jump);
        
    }

    void OnDrawGizmos()
    {
        if(groundCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
    }
}
