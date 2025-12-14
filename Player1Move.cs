using System.Collections;
using UnityEngine;

public class Player1Move : MonoBehaviour
{
    public int speed = 5;
    public float jumpHeight = 5;
    public Player1Move Player1;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    public Transform groundCheck;
    public float groundCheckRadius = 0.1f;
    public LayerMask groundLayer;

    private bool isGrounded;

    public GameObject VitaminText;
    public GameObject SugarText;
    public AudioSource audioSource1;
    public AudioClip BrocolliSound;
    public AudioClip SugarSound;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        
    }

    void Update()
    {
        // Check if grounded
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // Horizontal movement
        float horizontal = 0f;

        if (Input.GetKey(KeyCode.A))
        {
            horizontal = -speed;
            spriteRenderer.flipX = true;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            horizontal = speed;
            spriteRenderer.flipX = false;
        }

        rb.velocity = new Vector2(horizontal, rb.velocity.y);

        // Jump
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpHeight);
        }
    }

    // Visualize ground check circle in editor
    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }

    public void AddJump(int amount)
    {
        jumpHeight += amount;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Brocolli"))
        {
            audioSource1.PlayOneShot(BrocolliSound);

            VitaminText.SetActive(true);
            StartCoroutine(TextBoxPopUp(Player1));


        }

        IEnumerator TextBoxPopUp(MonoBehaviour playerScript)
        {
            yield return new WaitForSeconds(3f);
            VitaminText.SetActive(false);

        }

        if (other.CompareTag("Sugar"))
        {
            audioSource1.PlayOneShot(SugarSound);
            SugarText.SetActive(true);
            StartCoroutine(SugarTextPopUp(Player1));
        }
        IEnumerator SugarTextPopUp(MonoBehaviour playerScript)
        {
            yield return new WaitForSeconds(4.5f);
            SugarText.SetActive(false);


        }
    }

    }