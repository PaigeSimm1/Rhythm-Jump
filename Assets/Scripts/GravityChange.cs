using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using Unity.Mathematics;
using UnityEngine;

public class GravityChange : MonoBehaviour
{

    GameObject player;

    // Start is called before the first frame update
   public void Start()
    {
        player = GameObject.FindWithTag("Player");
    }

    private void OnTriggerEnter2D(Collider2D gravity)
    {
        player.GetComponent<Rigidbody2D>().gravityScale = -10; // Reverses the gravity if they enter the Gravity Trigger area
        player.GetComponent<PlayerController>().ReversedGravity = true;
    }

     private void OnTriggerExit2D(Collider2D gravity)
    {
        player.GetComponent<Rigidbody2D>().gravityScale = 10; // Switches gravity back once they leave
        player.GetComponent<PlayerController>().ReversedGravity = false;
    }
}
