using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public class ItemCollection : MonoBehaviour
{
    int StarsCollected = 0;
    
    [SerializeField] private TextMeshProUGUI scoreText;

    private void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.gameObject.CompareTag("Star")) // Checks if the object has the Star tag
        {
            Destroy(other.gameObject); // Destroys the star
            Debug.Log(StarsCollected);
            StarsCollected++; // Increases the Stars Collected stat by 1
            scoreText.text = StarsCollected.ToString(); // Updates the UI text to the new score
            return;
            
        }
    }
}