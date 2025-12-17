using UnityEngine;

public class Agent : Alien
{
    private void OnTriggerEnter2D(Collider2D other)
    {   
        var victim = other.gameObject.GetComponentInParent<Victim>();
        if (victim)
        {
            Abduct(victim);
        }
    }
}
