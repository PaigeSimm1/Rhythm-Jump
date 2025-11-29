using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FourScreens : MonoBehaviour
{
    [SerializeField] GameObject mainScreen;
    [SerializeField] GameObject fourScreens;

    // Start is called before the first frame update


    private void OnTriggerEnter2D(Collider2D splitscreen)
    {
        if (mainScreen.activeSelf == true && fourScreens.activeSelf != true)
        {
            fourScreens.SetActive(true);
            mainScreen.SetActive(false);
        }

        Debug.Log("Activated 4 screens");
        return;
    }
    
    private void OnTriggerExit2D(Collider2D splitscreen)
    {
        if (mainScreen.activeSelf != true && fourScreens.activeSelf == true)
        {
            mainScreen.SetActive(true);
            fourScreens.SetActive(false);
        }  
        
        Debug.Log("Activated 4 screens");
        return; 
    }

}
