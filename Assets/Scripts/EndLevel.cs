using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndLevel : MonoBehaviour
{
    public GameObject player;
    public CapsuleCollider2D capsuleCollider2D;

    private void Start()
    {
        player = GameObject.FindWithTag("Player");
    }
    private void OnTriggerEnter2D(Collider2D level)
    {
        if (player.GetComponent<BoxCollider2D>().IsTouching(capsuleCollider2D))
        {
            SceneManager.LoadScene(1);
        }
    }
}
