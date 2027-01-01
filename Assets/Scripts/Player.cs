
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

   private bool touchLeftHeld;
   private bool touchRightHeld;
   private bool touchJumpHeld;
   private bool touchJumpQueued;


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
         audioSource.spatialBlend = 0f;

        if(sprite == null) sprite = GetComponentInChildren<SpriteRenderer>();
        if(anim == null) anim = GetComponentInChildren<Animator>();
    }

    public void LeftButtonDown()
    {
        touchLeftHeld = true;
        if(inverseControls != null) inverseControls.SetTouchLeft(true);
    }
    public void LeftButtonUp()
    {
        touchLeftHeld = false;
        if(inverseControls != null) inverseControls.SetTouchLeft(false);
    }

    public void RightButtonDown()
    {
        touchRightHeld = true;
        if(inverseControls != null) inverseControls.SetTouchRight(true);
    }
    public void RightButtonUp()
    {
        touchRightHeld = false;
        if(inverseControls != null) inverseControls.SetTouchRight(false);
    }
    public void JumpButtonDown()
    {
        if(!touchJumpHeld)
          touchJumpQueued = true;
        touchJumpHeld = true;

    }
    public void JumpButtonUp()
    {
        touchJumpHeld = false;
    }
    void Update()
    {
        if(inverseControls != null)
        {
            moveX = inverseControls.GetHorizontalInput();
        }
        else
        {
            float touchAxis = (touchRightHeld ? 1f : 0f) - (touchLeftHeld ? 1f : 0f);
            moveX = Mathf.Abs(touchAxis) > 0.01f ? touchAxis : Input.GetAxisRaw("Horizontal");
        }

      if(reverse) 
         moveX = -moveX;

      if(groundCheck != null) 
        onGround = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);

    bool KeyJumpPressed = Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow);
    bool KeyJumpHeld = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);

    bool jumpPressed = KeyJumpPressed || touchJumpQueued;
    jumpHeld = KeyJumpHeld || touchJumpHeld;
    
    if(jumpPressed && onGround)
        {
            Jump();
        }
        touchJumpQueued = false;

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
