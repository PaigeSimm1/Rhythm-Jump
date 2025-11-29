using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonController : MonoBehaviour
{
    public int SceneNumber;

    public void LevelSelect()
    {
        SceneManager.LoadScene(SceneNumber);
        Debug.Log("Loading scene...");
    }
}
