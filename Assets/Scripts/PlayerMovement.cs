using System;
using UnityEngine;
using UnityEngine.XR;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float knockbackForce = 4f;
    public float moveDir = 0;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer sprite;

    private bool isGrounded = false;
    private bool onPlatform = false;
    private bool gettingKnockback = false;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    public LayerMask platformLayer;

    public GameObject coinSFX;
    public GameObject jumpSFX;
    public GameObject normalHurtSFX;
    public GameObject extremeHurtSFX;
    private int hurtStatus = 0;
    private int maxHurt = 500;

    private float knockbackTimer = 0f;

    private Vector3 initialPos;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();

        initialPos = transform.position;

    }

    // Update is called once per frame
    void Update()
    {
        print(hurtStatus);
        if (hurtStatus > 0) 
        { 
            hurtStatus++;
            animator.SetInteger("HurtStatus", hurtStatus);
        } 
        if(hurtStatus >= maxHurt) respawn();

        //Interpret Inputs
        if (Input.GetKey(KeyCode.A)) moveDir = -1f;
        if (Input.GetKey(KeyCode.D)) moveDir = 1f;
        if ((!Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D)) || (Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.D)))
            moveDir = 0;

        //Move Player
        if (!gettingKnockback && hurtStatus == 0) rb.linearVelocity = new Vector2(moveDir * moveSpeed, rb.linearVelocity.y);
        else knockbackTimer += 1 * Time.deltaTime;

        //Change Animator Variables for idle, walking, and jumping
        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        animator.SetBool("IsJumping", !(isGrounded || onPlatform));

        //Jump
        if (Input.GetKeyDown(KeyCode.Space) && (isGrounded || onPlatform) && hurtStatus == 0)
        {
            jump();
        }

        //Has the Player look in the correct direction
        if (moveDir < 0) sprite.flipX = true;
        else if (moveDir > 0) sprite.flipX = false;

        if (transform.position.y < -6.5f)
        {
            GameObject temp = Instantiate(normalHurtSFX, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);
            respawn();
        }
    }

    private void respawn()
    {
        rb.gravityScale = 2f;
        hurtStatus = 0;
        animator.SetInteger("HurtStatus", hurtStatus);

        rb.linearVelocity = new Vector2(0, 0);
        transform.position = initialPos;
    }

    private void FixedUpdate()
    {
        
        if (knockbackTimer >= 0.125f || knockbackTimer == 0f) 
        { 
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
            onPlatform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer);
        }

        Collider2D platform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer);
        if (onPlatform) transform.SetParent(platform.transform);
        else transform.SetParent(null);

        if (isGrounded || onPlatform) gettingKnockback = false;
    }

    private void jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        GameObject temp = Instantiate(jumpSFX, transform.position, Quaternion.identity);
        Destroy(temp, 1.0f);

    }




    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Coin"))
        {
            GameObject temp = Instantiate(coinSFX, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);
            Destroy(collision.gameObject);
        }
        else if (collision.gameObject.CompareTag("Enemy") && (isGrounded || onPlatform))
        {
            gettingKnockback = true;
            isGrounded = false;
            knockbackTimer = 0.01f;
            if (collision.transform.position.x < transform.position.x)
            {
                rb.linearVelocity = new Vector2(knockbackForce, knockbackForce);
            }
            else
            {
                rb.linearVelocity = new Vector2(-knockbackForce, knockbackForce);
            }
        }
        else if (collision.gameObject.CompareTag("Poison") && hurtStatus == 0)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y / 3);
            rb.gravityScale = 0.01f;
            hurtStatus = 1;
            animator.SetInteger("HurtStatus", hurtStatus);
            GameObject temp = Instantiate(extremeHurtSFX, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);
        }
        else if (collision.gameObject.CompareTag("Bouncy"))
        {
            jump();
        }
        else if (collision.gameObject.CompareTag("Spike") && rb.linearVelocity.y < 0 && hurtStatus == 0)
        {
            rb.linearVelocity = new Vector2(0, -0.25f);
            rb.gravityScale = 0;
            hurtStatus = 1;
            animator.SetInteger("HurtStatus", hurtStatus);
            GameObject temp = Instantiate(normalHurtSFX, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);
        }

    }

    
}
