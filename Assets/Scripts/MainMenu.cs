using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class MainMenu : MonoBehaviour
{
    // public GameObject panel;

    // public bool isHighlighted;

    // private void Start()
    // {
    //     panel = transform.Find("Highlight").gameObject;

    //     panel.GetComponent<SpriteRenderer>().enabled = false;
    // }

    // public void OnPointerEnter(PointerEventData eventData)
    // {
    //     isHighlighted = true;
    //     Debug.Log("Element is highlighted");
    // }

    // public void OnPointerExit(PointerEventData eventData)
    // {
    //     isHighlighted = false;
    //     Debug.Log("Element is no longer highlighted");
    // }
    // private void Update()
    // {
    //     {
    //         if (isHighlighted == true)
    //         {
    //             panel.GetComponent<SpriteRenderer>().enabled = true;
    //         }

    //         else if (isHighlighted != true)
    //         {
    //             panel.GetComponent<SpriteRenderer>().enabled = false;
    //         }
    //     }
    // }

    public void PlayGame()
    {
        // Can use a serialized variable here to improve code flexibility.
        SceneManager.LoadScene(1);
    }

    /// <summary>
    /// Called to quit the game.
    /// </summary>
    public void QuitGame()
    {
        //Application.Quit(); // Closes the built application.
        Debug.Log("Quit");
    }
    
}
