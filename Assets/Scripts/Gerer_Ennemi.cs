using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gerer_Ennemi : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.name == "Torpille_Joueur(Clone)")
        {
            Destroy(collision.gameObject);
            GameObject.Find("Action").GetComponent<Gerer_Points>().compteurPoints += 250;
            GameObject.Find("Action").GetComponent<Gerer_Vies>().compteurDixMillePoints += 250;
        }
        if (collision.transform.name == "sous_marin_joueur")
        {
            GameObject.Find("Action").GetComponent<Gerer_Vies>().collisionEnnemi = true;
        }
        if(collision.transform.name == "bombe_ennemie(Clone)")
        {
            Destroy(collision.gameObject);
        }

        Destroy(gameObject);
    }
}
