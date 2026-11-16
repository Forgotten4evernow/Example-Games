using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class ColorSwapper : MonoBehaviour
{
    public List<GameObject> Targets;
    public List<SpriteRenderer> targetSprites;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for(int i = 0; i < Targets.Count; i = i + 1)
        {
            targetSprites.Add(Targets[i].GetComponent<SpriteRenderer>());
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.spaceKey.isPressed)
        {
            foreach (SpriteRenderer sr in targetSprites)
            {
                sr.color = Color.red;
            }
        }
    }
}
