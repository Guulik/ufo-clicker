using System;
using UnityEngine;

public class Alien : MonoBehaviour
{
    public static event Action OnAbduct;
    protected void Abduct(Victim victim)
    {
        if (victim == null || victim.Equals(null)) return;

        victim.GetAbducted();
        GameManager.Instance.AddAbducted();
        OnAbduct?.Invoke();
    }
}
