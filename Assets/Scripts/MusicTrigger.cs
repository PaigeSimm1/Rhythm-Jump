using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class MusicTrigger : MonoBehaviour
{

    public AudioSource Music;
    public GameObject player;
    public BoxCollider2D MusicCollider;
    

    private void Start()
    {
        player = GameObject.FindWithTag("Player");
    }
    
    // Script is used to make the music play at the same time every time you load the scene. If I used Play on Awake, it wouldn't be in sync once you die.
    private void OnTriggerEnter2D(Collider2D music)
    {
        if (player.GetComponent<BoxCollider2D>().IsTouching(MusicCollider.GetComponent<BoxCollider2D>()))
        {
             Music.Play(); 
            // Plays music once you hit the music trigger
            Debug.Log("Played music");
        }
        
    }
}
