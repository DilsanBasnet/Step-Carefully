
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

   public SpriteRenderer sprite;
   public Animator anim;

   public AudioClip jumpSfx;

   private Rigidbody2D rb;
   private AudioSource audioSource;
   private float moveX;
   private bool onGround;
   private bool jumpHeld;

   private InverseControls inverseControls;


   private void Awake()
    {
        inverseControls = GetComponent<InverseControls>();
    }


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
         audioSource = GetComponent<AudioSource>();
         if(audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
         audioSource.playOnAwake = false;

        if(sprite == null) sprite = GetComponentInChildren<SpriteRenderer>();
        if(anim == null) anim = GetComponentInChildren<Animator>();
    }
    void Update()
    {
        moveX = inverseControls != null ? inverseControls.GetHorizontalInput() : Input.GetAxisRaw("Horizontal");

      if(reverse) 
         moveX = -moveX;

      if(groundCheck != null) 
        onGround = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);
        
        bool jumpPressed = Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow);
    jumpHeld = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);

    if(jumpPressed && onGround)
        {
            Jump();
        }

        FlipSprite();
        UpdateAnim();

        if(inverseControls != null) 
           inverseControls.ApplyFacing(moveX);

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

        if(jumpSfx != null && audioSource != null)
            audioSource.PlayOneShot(jumpSfx);
        
    }

void FlipSprite()
    {
        if(sprite == null) return;

        if(moveX > 0f) 
        sprite.flipX = true;
        else if(moveX < 0f) 
        sprite.flipX = false;
    }

    void UpdateAnim()
    {
        if(anim == null) return;
        anim.SetFloat("speed", Mathf.Abs(moveX));
        anim.SetBool("grounded", onGround);
    }

    void OnDrawGizmos()
    {
        if(groundCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
    }
}
