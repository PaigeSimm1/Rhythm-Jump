using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    // Movement Variables
    public float Speed = 1.0f;
    public float JumpForce = 1.0f;
    public float RotationSpeed = 1.0f;
    
    // Visual Variables
    public Transform CubeVisual;
    public ParticleSystem GroundParticles;
    public float TimeBetweenParticles = 0.1f;
    private float LastTimeParticles;

    // Layer Variables
    public LayerMask GroundLayer;
    public Transform SideCollider;
    private int TrapLayer;
    private Rigidbody2D rb;

    
    [HideInInspector] public bool Dead;

    // Ground check variables
    private bool WasGround;
    public bool IsGrounded;
    private bool Jump;  

    public int currentScene;

    private GameObject GravityChanger;

    public bool ReversedGravity;

    
 

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        TrapLayer = LayerMask.NameToLayer("Trap");
        Dead = false;
        GroundLayer = LayerMask.GetMask("Ground");
        GravityChanger = GameObject.FindWithTag("Trigger");
    }


    private void Update()
    {
        // If grounded, allows for the player to rotate 
        if (IsGrounded)
        {
            Quaternion rot = CubeVisual.rotation;
            rot.z = 0.0f;
            CubeVisual.rotation = rot;
            
            // Emits ground particles if on the floor
            if (LastTimeParticles + TimeBetweenParticles < Time.time)
            {
                GroundParticles.Emit(1);
                LastTimeParticles = Time.time;
            }

            // DOESNT WORK
            if (!WasGround)
            {
                PostProcessing.Instance.ChangeColors(); // Changes colors every time the player jumps (is not grounded)
                Debug.Log("Changed colors");
            }
        }
        else
        {
            CubeVisual.Rotate(Vector3.back * RotationSpeed * Time.deltaTime); // Rotates the player based on the rotation speed variable in real time
        }

        // If you jump, it checks that you're grounded and are pressing one of the jump buttons
        Jump = IsGrounded && (Jump || IsInput());
        WasGround = IsGrounded;
    }

    private void FixedUpdate()
    {
        // Resets position if you die
        if (Dead)
        {
            rb.velocity = Vector2.zero;
            return;
        }

        // This is the code that makes it so the player is constantly moving to the right
        Vector2 velocity = rb.velocity;
        velocity.x = Speed * Time.fixedDeltaTime;
        rb.velocity = velocity;

        // Sets up jumping
        if (Jump)
        {
            // Jumps upwards if gravity isn't reversed
            if (IsGrounded == true && ReversedGravity == false)
            {
            rb.AddForce(Vector2.up * JumpForce * rb.mass, ForceMode2D.Impulse);
            Debug.Log("Jumped");
            Jump = false;
            }
            else 
            {
                // Jumps downwards if gravity is reversed
                Debug.Log("Jump reverse called");
                rb.AddForce(Vector2.down * JumpForce * rb.mass, ForceMode2D.Impulse);
                Jump = false;
            }   
        }
    }

    
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Kills you if you touch the spikes
        if (other.gameObject.layer == TrapLayer)
        {
            Die();
        }
        
        // Kills you if you hit the side of a platform
        if (SideCollider.GetComponent<BoxCollider2D>().IsTouchingLayers(GroundLayer))
        {
            Die();
        }
    }

    
    // Disables the player image if you die and sets the Dead bool to true
    public void Die()
    {
        Dead = true;
        GetComponentInChildren<SpriteRenderer>().enabled = false;
        if (Dead)
        {
           new WaitForSeconds(1.0f);
           SceneManager.LoadScene(currentScene);
        }
    }

    // Jump buttons
    private bool IsInput()
    {
        return Input.GetKeyDown(KeyCode.Space) ||
               Input.GetMouseButtonDown(0) ||
               Input.GetKeyDown(KeyCode.UpArrow) ||
               Input.touchCount > 0;
    }
}
