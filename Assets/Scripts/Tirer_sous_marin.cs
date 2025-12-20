using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tirer_sous_marin : MonoBehaviour
{
   // public Deplacement_Sous_marin Deplacement_Sous_marin;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public float force = 250;
    public float nbSecondes = 0.3f;
    private float compteurSecondes = 0.3f;
    // Update is called once per frame
    void Update()
    {
        compteurSecondes += Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Space) && compteurSecondes >= nbSecondes)
        {
            compteurSecondes = 0;
            GameObject sous_marin = GameObject.Find("sous_marin_joueur");

            GameObject torpille = GameObject.Find("Torpille_Joueur");


            if(sous_marin.GetComponent<Deplacement_Sous_marin>().droite == true)
            {
                GameObject torpilleCopie = Instantiate(GameObject.Find("Torpille_Joueur"));
                torpilleCopie.GetComponent<SpriteRenderer>().enabled = true;
                torpilleCopie.GetComponent<Rigidbody2D>().AddForce(new Vector2(force, 0), ForceMode2D.Force);
                torpilleCopie.transform.position = new Vector3(sous_marin.transform.position.x + 1.1f, sous_marin.transform.position.y + -0.15f, 0); //Positionner
            }
            if (sous_marin.GetComponent<Deplacement_Sous_marin>().droite == false)
            {
                GameObject torpilleCopie = Instantiate(GameObject.Find("Torpille_Joueur"));
                torpilleCopie.GetComponent<SpriteRenderer>().enabled = true;
                torpilleCopie.transform.Rotate(0, 0, -180);
                torpilleCopie.GetComponent<Rigidbody2D>().AddForce(new Vector2(-force, 0), ForceMode2D.Force);
                torpilleCopie.transform.position = new Vector3(sous_marin.transform.position.x + -1.1f, sous_marin.transform.position.y + -0.15f, 0); //Positionner
            }
            
        }
    }
}
