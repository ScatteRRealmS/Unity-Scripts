using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    // public static event Action<int> OnStrengthChanged;
    [Header("Max levels: ")]

    public float MaxJump;

    public float MaxStrength;

    [Header("References:")]
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    [Header("Audio:")]
    public AudioClip CornSound;
    public AudioClip SugarSound;
    public AudioClip BrocolliSound;

    public AudioSource audioSource1;

    [Header("TextPopUps")]
    public GameObject VitaminText;
    public GameObject StrengthText;
    public GameObject SugarText;
    public GameObject JumpFullText;

    public GameObject StrengthFullText;


    [Header("Settings:")]
    [SerializeField] public int Strength = 1;

    [SerializeField] public int speed = 5;

    [SerializeField] private float horizontal = 0f;

    [SerializeField] public int jumpHeight = 5;

    public KeyCode moveLeftKey;
    public KeyCode moveRightKey;

    public KeyCode jumpKey;

    private bool isGrounded;

    public Transform groundCheck;
    public float groundCheckRadius = 0.1f;
    public LayerMask groundLayer;


    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

    }

    private void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (Input.GetKey(moveLeftKey))
        {
            horizontal = -speed;
            spriteRenderer.flipX = true;
            animator.SetBool("IsRunning", true);
        }
        else if (Input.GetKey(moveRightKey))
        {
            horizontal = speed;
            spriteRenderer.flipX = false;
            animator.SetBool("IsRunning", true);
        }

        else
        {
            horizontal = 0f;
            animator.SetBool("IsRunning", false);
        }
        
        rb.velocity = new Vector2(horizontal, rb.velocity.y);

        // Jump
        if (Input.GetKeyDown(jumpKey) && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpHeight);
        }
    }
    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }

    public void AddStrength(int amount)
    {
        audioSource1.PlayOneShot(CornSound);
        VitaminText.SetActive(false);
        JumpFullText.SetActive(false);
        SugarText.SetActive(false);
        StrengthText.SetActive(true);
        StartCoroutine(TextBoxPopUp2(this));
        Strength += amount;
    }
    public void AddJump(int amount)
    {
        audioSource1.PlayOneShot(BrocolliSound);
        StrengthText.SetActive(false);
        JumpFullText.SetActive(false);
        SugarText.SetActive(false);
        VitaminText.SetActive(true);
        StartCoroutine(TextBoxPopUp2(this));
        jumpHeight += amount;
    }

    public void SugarEffect()
    {
        speed += 10;
        StartCoroutine(SpeedEffect());
    }
    private IEnumerator SpeedEffect()
    {
        yield return new WaitForSeconds(2f); // Speed boost lasts 2 seconds
        speed = 1;
        yield return new WaitForSeconds(4f); // Slowed for 4 seconds
        speed = 5; // Reset speed
    }

    public void JumpFull()
    {
        VitaminText.SetActive(false);
        StrengthText.SetActive(false);
        SugarText.SetActive(false);
        JumpFullText.SetActive(true);
        StartCoroutine(FullTextPopUp(this));

    }
    IEnumerator FullTextPopUp(MonoBehaviour playerScript)
    {
        yield return new WaitForSeconds(3f);
        JumpFullText.SetActive(false);
        StrengthFullText.SetActive(false);
    }

    public void StrengthFull()
    {
        VitaminText.SetActive(false);
        StrengthText.SetActive(false);
        SugarText.SetActive(false);
        JumpFullText.SetActive(false);
        StrengthFullText.SetActive(true);
        StartCoroutine(FullTextPopUp(this));

    }
    IEnumerator TextBoxPopUp2(MonoBehaviour playerScript)
        {
            yield return new WaitForSeconds(3f);
            StrengthText.SetActive(false);
            VitaminText.SetActive(false);
            SugarText.SetActive(false);

        }

    private void OnTriggerEnter2D(Collider2D other)
    {


        if (other.CompareTag("Sugar"))
        {

            audioSource1.PlayOneShot(SugarSound);
            VitaminText.SetActive(false);
            StrengthText.SetActive(false);
            JumpFullText.SetActive(false);
            SugarText.SetActive(true);
            StartCoroutine(TextBoxPopUp2(this));
        }

    }
}
