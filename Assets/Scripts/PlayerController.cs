using UnityEngine;
using UnityEngine.InputSystem;


public enum LookDirection
{
    Left = 0, 
    Right = 1,
}

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private float playerSpeed = 10f;

    [SerializeField]
    private float jumpForce = 5f;

    [SerializeField]
    private InputActionReference movementInput;

    [SerializeField]
    private InputActionReference jumpInput;

    [SerializeField]
    private InputActionReference attackInput;

    [SerializeField]
    private float currentHealth = 100f;

    [SerializeField]
    private float maxHealth = 100;

    [SerializeField]
    private bool isGrounded = true;

    private Rigidbody2D rb;

    [SerializeField]
    private AttackProjectile attackPrefab;

    [SerializeField]
    private float shootOffset = 0.1f;


    [SerializeField]
    Animator myAnimator;


    private LookDirection playerLookDirection = LookDirection.Right;



    private void Awake() //Que inicialice el rigybody al ejecutar el juego
    {
        rb = GetComponent<Rigidbody2D>();
    }



    public void Start()
    {
        currentHealth = maxHealth;
        myAnimator = GetComponent<Animator>();
    }

    private void Update()
    {

        float inputX = movementInput.action.ReadValue<Vector2>().x;
        rb.linearVelocityX = inputX * playerSpeed;

        if (inputX > 0)
        {
            playerLookDirection = LookDirection.Right;
        }

        else if (inputX < 0) 
        {
            playerLookDirection = LookDirection.Left;
        }


        if (jumpInput.action.WasPressedThisFrame() && isGrounded)
        {
            rb.linearVelocityY = jumpForce; //Indico que es la Y porque sino le da valor a la x tambien
        }

        if (attackInput.action.WasPerformedThisFrame())
        {
            Attack();
        }

        myAnimator.SetBool("IsGrounded", isGrounded);
        myAnimator.SetFloat("Speed", Mathf.Abs(GetComponent<Rigidbody2D>().linearVelocityX));

    }

    public void ReduceHealth(float damageRecieved)
    {
        currentHealth -= damageRecieved;
        if (currentHealth <= 0f)
        {
            DeathPlayer();
        }
    }


    public void DeathPlayer()
    {
        this.transform.position = FindAnyObjectByType<CheckpointManager>().actualcheckpoint.position;
        currentHealth = maxHealth;
    }   


    private void OnCollisionEnter2D(Collision2D collision) //Prefiero hacer una comprobación de que toca el suelo y ya dejarle saltar
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }


    private void Attack()
    {
        float xOffset = shootOffset;
        if (playerLookDirection == LookDirection.Left)
        {
            xOffset = -shootOffset;
        }

        AttackProjectile newProjectile = Instantiate(attackPrefab, this.transform.position + new Vector3(xOffset, 0, 0), attackPrefab.transform.rotation);
        newProjectile.InitProjectile(playerLookDirection);
    }

}
