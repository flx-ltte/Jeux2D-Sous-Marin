using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Gerer_Vies : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public int compteurVies = 3;
    public bool collisionEnnemi = false;
    public bool PasPlongeur = false;
    public int compteurDixMillePoints = 0;


    public int compteurPlongeur = 0;

    public bool plongeurDepose = false;
    //public bool vies_1 = true;
    //public bool vies_2 = true;
    //public bool vies_3 = true;
    //public bool vies_4 = false;
    //public bool vies_5 = false;
    //public bool vies_6 = false;
    public int test = 2;
    // Update is called once per frame   
    void Update()
    {


        GameObject sous_marin = GameObject.Find("sous_marin_joueur");

        if (sous_marin.transform.position.y > 2.215f && compteurPlongeur == 0 && plongeurDepose == false && test ==2)
        {
            test = 1;
            Debug.Log("enleve une vie");
            PasPlongeur = true;
            plongeurDepose = true;

        }
        if (sous_marin.transform.position.y >= 2.215f && compteurPlongeur >= 1 && plongeurDepose == false)
        {
            plongeurDepose = true;
            GameObject.Find("Action").GetComponent<Gerer_Points>().compteurPoints += 2000 * compteurPlongeur;
            compteurDixMillePoints += 2000 * compteurPlongeur;
            compteurPlongeur = 0;

                GameObject.Find("NbPlongeur_1").GetComponent<SpriteRenderer>().enabled = false;
                GameObject.Find("NbPlongeur_2").GetComponent<SpriteRenderer>().enabled = false;
                GameObject.Find("NbPlongeur_3").GetComponent<SpriteRenderer>().enabled = false;
                GameObject.Find("NbPlongeur_4").GetComponent<SpriteRenderer>().enabled = false;
                GameObject.Find("NbPlongeur_5").GetComponent<SpriteRenderer>().enabled = false;
                GameObject.Find("NbPlongeur_6").GetComponent<SpriteRenderer>().enabled = false;

        }
        if (GameObject.Find("Action").GetComponent<Gerer_Oxygene>().sousLeau)
        {
            plongeurDepose = false;
            test = 2;

        }

        if (compteurDixMillePoints >= 10000)
        {
            if (compteurVies <= 5 && compteurVies != 0)
            {
                compteurVies++;
            }
            switch (compteurVies)
            {
                case 2:
                    GameObject.Find("Vie_2").GetComponent<SpriteRenderer>().enabled = true;
                    compteurDixMillePoints = compteurDixMillePoints - 10000;
                    break;
                case 3:
                    GameObject.Find("Vie_3").GetComponent<SpriteRenderer>().enabled = true;
                    compteurDixMillePoints = compteurDixMillePoints - 10000;
                    break;
                case 4:
                    GameObject.Find("Vie_4").GetComponent<SpriteRenderer>().enabled = true;
                    compteurDixMillePoints = compteurDixMillePoints - 10000;
                    break;
                case 5:
                    GameObject.Find("Vie_5").GetComponent<SpriteRenderer>().enabled = true;
                    compteurDixMillePoints = compteurDixMillePoints - 10000;
                    break;
                case 6:
                    GameObject.Find("Vie_6").GetComponent<SpriteRenderer>().enabled = true;
                    compteurDixMillePoints = compteurDixMillePoints - 10000;
                    break;

            }
        }
        //enleve une vie si le jouer n'a plus d'oxygene 
       if( GetComponent<Gerer_Oxygene>().compteurSecondes == 0f || collisionEnnemi == true || PasPlongeur == true)
        {
            switch (compteurVies)
            {
                case 1:
                    GameObject.Find("Vie_1").GetComponent<SpriteRenderer>().enabled = false;
                    GetComponent<Gerer_Oxygene>().compteurSecondes = 20f;
                    collisionEnnemi = false ;
                    PasPlongeur = false;
                    break;
                case 2:
                    GameObject.Find("Vie_2").GetComponent<SpriteRenderer>().enabled = false;
                    GetComponent<Gerer_Oxygene>().compteurSecondes = 20f;
                    collisionEnnemi = false;
                    PasPlongeur = false;
                    break;
                case 3:
                    GameObject.Find("Vie_3").GetComponent<SpriteRenderer>().enabled = false;
                    GetComponent<Gerer_Oxygene>().compteurSecondes = 20f;
                    collisionEnnemi = false;
                    PasPlongeur = false;
                    break;
                case 4:
                    GameObject.Find("Vie_4").GetComponent<SpriteRenderer>().enabled = false;
                    GetComponent<Gerer_Oxygene>().compteurSecondes = 20f;
                    collisionEnnemi = false;
                    PasPlongeur = false;
                    break;
                case 5:
                    GameObject.Find("Vie_5").GetComponent<SpriteRenderer>().enabled = false;
                    GetComponent<Gerer_Oxygene>().compteurSecondes = 20f;
                    collisionEnnemi = false;
                    PasPlongeur = false;
                    break;
                case 6:
                    GameObject.Find("Vie_6").GetComponent<SpriteRenderer>().enabled = false;
                    GetComponent<Gerer_Oxygene>().compteurSecondes = 20f;
                    collisionEnnemi = false;
                    PasPlongeur = false;
                    break;
            }
            compteurVies--;
       }


            switch (compteurPlongeur)
            {
                case 1:
                    GameObject.Find("NbPlongeur_1").GetComponent<SpriteRenderer>().enabled = true;
                    break;
                case 2:
                    GameObject.Find("NbPlongeur_2").GetComponent<SpriteRenderer>().enabled = true;
                    break;
                case 3:
                    GameObject.Find("NbPlongeur_3").GetComponent<SpriteRenderer>().enabled = true;
                    break;
                case 4:
                    GameObject.Find("NbPlongeur_4").GetComponent<SpriteRenderer>().enabled = true;
                    break;
                case 5:
                    GameObject.Find("NbPlongeur_5").GetComponent<SpriteRenderer>().enabled = true;
                    break;
                case 6:
                    GameObject.Find("NbPlongeur_6").GetComponent<SpriteRenderer>().enabled = true;
                    break;
            }

        

        //Fin du jeu
        if (compteurVies == 0)
       {
            Time.timeScale = 0f;
       }
    }
}
