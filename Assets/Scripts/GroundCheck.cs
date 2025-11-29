using UnityEngine;

public class GroundCheck : MonoBehaviour
{

    GameObject player;
    public LayerMask GroundLayer;
    public Transform CheckGround;
    
    
    void Start()
    {
        player = GameObject.FindWithTag("Player");
    }

private void Update()
{
    Ground();
}

private void Ground()
{

    if (CheckGround.GetComponent<BoxCollider2D>().IsTouchingLayers(GroundLayer)) // Checks if player is touching the set ground layer
    {
        player.GetComponent<PlayerController>().IsGrounded = true; // Changes the IsGrounded bool to true if so
    }
    else 
    {
        player.GetComponent<PlayerController>().IsGrounded = false; // Sets the IsGrounded bool to false if they aren't touching the ground
    }
}
}
