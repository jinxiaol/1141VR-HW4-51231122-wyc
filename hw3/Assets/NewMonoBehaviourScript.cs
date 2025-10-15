using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public class NewMonoBehaviourScript : MonoBehaviour
{
    float rotSpeed = 0;
    void Start()
    {
        Application.targetFrameRate = 60;
    }
    void Update()
    {
        if(Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            this.rotSpeed = 10;
        }
        transform.Rotate(0, 0, this.rotSpeed);
        this.rotSpeed *= 0.99f;
    }
} 
