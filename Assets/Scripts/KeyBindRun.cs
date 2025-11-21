using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class KeyBindRun : MonoBehaviour
{
    public InputActionAsset stevensPlayerAction;
    public Animator stevensAnimator;

    void Update()
    {
        if (stevensPlayerAction.FindAction("Move").IsPressed())
        {
            stevensAnimator.SetBool("Run", true);
        }
        else
            stevensAnimator.SetBool("Run", false);
        
    }
}