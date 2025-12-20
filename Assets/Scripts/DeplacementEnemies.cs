using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class DeplacementEnemies : MonoBehaviour
{
    int test;
    // Start is called before the first frame update
    void Start()
    {
       test = compte();
    }

    public float force = 100;
    public float nbSecondes = 3;
    private float compteurSecondes = 0;
    private float compteurSecondesDifficutle = 0;
    private string nomEnnemi = "";

    // Update is called once per frame
    void Update()
    {
        compteurSecondes += Time.deltaTime;
        compteurSecondesDifficutle += Time.deltaTime;
        if(GameObject.Find("Action").GetComponent<Gerer_Points>().compteurPoints %10000 == 0 && GameObject.Find("Action").GetComponent<Gerer_Points>().compteurPoints != test  )
        {
            nbSecondes -= 0.5f;
            test = compte();
        }
        if (compteurSecondes >= nbSecondes)
        {
            int caseEnnemie = Random.Range(1, 101);
            //choix de l ennemi
            if(caseEnnemie>=1 && caseEnnemie<=50)
            {
                nomEnnemi = "Requin";
            }
            else if (caseEnnemie>=51 && caseEnnemie <= 85)
            {
                nomEnnemi = "sous-marin";
            }
            else
            {
                nomEnnemi = "plongeur";
            }

            float hauteur = Random.Range(-2, 2);


            GameObject ennemiCopie = Instantiate(GameObject.Find(nomEnnemi));
            ennemiCopie.GetComponent<SpriteRenderer>().enabled = true;
            GameObject sous_marin = GameObject.Find("sous-marin");
            GameObject torpille = GameObject.Find("BombeEnnemie");
            if (hauteur == -2 || hauteur == 1)
            {
                
                ennemiCopie.transform.position = new Vector3(11, hauteur, 0); //Positionner
                ennemiCopie.GetComponent<Rigidbody2D>().AddForce(new Vector2(force * -1, 0), ForceMode2D.Force);
                //if (nomEnnemi == "sous-marin")
                

            }
            else
            {
                ennemiCopie.transform.position = new Vector3(-11, -0.5f, 0); //Positionner
                ennemiCopie.GetComponent<Rigidbody2D>().AddForce(new Vector2(force, 0), ForceMode2D.Force);
                ennemiCopie.transform.Rotate(0, -180, 0);
                //if (nomEnnemi == "sous-marin")
                
            }
            compteurSecondes = 0;
        }
    }

    public static int compte()
    {
        int compte = GameObject.Find("Action").GetComponent<Gerer_Points>().compteurPoints;
        return compte;
    }
}

