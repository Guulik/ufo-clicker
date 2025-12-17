using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class Victim : MonoBehaviour
{
    [SerializeField]private Animator abductionAnimation;
    [SerializeField]private Animator shadowAnimation;
    private bool _isAbducted;

    public async void GetAbducted()
    {
        if (_isAbducted) return;
        _isAbducted = true;
        if (abductionAnimation)
        {
            abductionAnimation.Play("Abduction");
        }
        if (shadowAnimation)
        {
            shadowAnimation.Play("Shadow Abduction");
        }
        await Task.Delay(300);
        if (this == null || gameObject == null) return;
        Destroy(gameObject);
    }
}
