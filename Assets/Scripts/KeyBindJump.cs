using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class KeyBindJump : MonoBehaviour
{
    public InputActionAsset stevensPlayerAction;
    public Animator stevensAnimator;

    void Update()
    {
        if (stevensPlayerAction.FindAction("Jump").IsPressed())
        {
            stevensAnimator.SetBool("Jump", true);
        }
        else
            stevensAnimator.SetBool("Jump", false);
        
    }
}