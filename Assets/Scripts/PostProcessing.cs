using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;


using Bloom = UnityEngine.Rendering.Universal.Bloom;

public class PostProcessing : MonoBehaviour
{
    public static PostProcessing Instance;

    private Volume Volume;


    private void Start()
    {
        Debug.Assert(Instance == null);
        Instance = this;

        Volume = GetComponent<Volume>();
    }

    // Update is called once per frame
    public void ChangeColors()
    {
        // Gets the different colors that the game changes to
        Color c = new Color(UnityEngine.Random.Range(0.0f, 1.0f),
                            UnityEngine.Random.Range(0.0f, 1.0f),
                            UnityEngine.Random.Range(0.0f, 1.0f));

        
        // Sets the bloom's tint to whatever color is set from ^
        Bloom bloom;
        if (Volume.profile.TryGet<Bloom>(out bloom))
        {
            bloom.tint.value = c;
        }
    }

    public void ColorWhite()
    {
        Color c = Color.white;
        Bloom bloom;
        if (Volume.profile.TryGet<Bloom>(out bloom))
        {
            bloom.tint.value = c;
        }
    }
}
