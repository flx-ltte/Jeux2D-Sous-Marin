using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Detruire_Torpille : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.name == "Torpille_Joueur(Clone)")
        {
            Destroy(collision.gameObject);
            GameObject.Find("Action").GetComponent<Gerer_Points>().compteurPoints += 50;
            GameObject.Find("Action").GetComponent<Gerer_Vies>().compteurDixMillePoints += 50;
            Destroy(gameObject);
        }
    }
}
