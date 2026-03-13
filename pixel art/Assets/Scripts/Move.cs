using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Scripting.APIUpdating;

public class Move : MonoBehaviour
{
    public float jumpForcePublic = 10f;
    public float playerSpeed;
    private float jumpForcePrivate = 5f;

    public Rigidbody2D rb;

    private Actions actions;

    private Vector2 directionMove;

    [SerializeField] private Animator PlayerAnimator;

    [SerializeField] private AudioSource AudioSourcePlayer;

    [SerializeField] private AudioClip sfxJump;
    [SerializeField] private AudioClip sfxJumpOnGround;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        actions = new Actions();
        actions.Player.Jump.performed += Jump;
    }

    private void OnEnable()
    {
        actions.Enable();
    }

    private void OnDisable()
    {
        actions.Disable();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        directionMove = actions.Player.Move.ReadValue <Vector2>();

        transform.Translate(directionMove * playerSpeed * Time.deltaTime);

        PlayerAnimator.SetFloat("eixoX", directionMove.x);
        PlayerAnimator.SetFloat("eixoY", directionMove.y);

        // [0,0]


        if(directionMove != Vector2.zero)
        {
            PlayerAnimator.SetInteger("andar",1);
        }
        else
        {
             PlayerAnimator.SetInteger("andar",0);

        }

        if(directionMove.x > 0)
        {
            transform.localScale = new Vector2(-3.2f, 3.2f);
        }
        else if(directionMove.x < 0)
        {
            transform.localScale = new Vector2(3.2f, 3.2f);
        }
        
    }
    private void Jump(InputAction.CallbackContext ctx)
    {
        rb.AddForce(Vector2.up * jumpForcePublic, ForceMode2D.Impulse); 
        AudioSourcePlayer.clip = sfxJump;
        AudioSourcePlayer.Play();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag( "Ground"))
        {
            AudioSourcePlayer.PlayOneShot(sfxJumpOnGround);
        }
    }
}