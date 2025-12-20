using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Test_ennemi : MonoBehaviour
{
    // public Deplacement_Sous_marin Deplacement_Sous_marin;
    // Start is called before the first frame update
    void Start()
    {

    }
    public float force = 150;
    public float nbSecondes = 3f;
    public float compteurSecondes = 0f;
    // Update is called once per frame
    void Update()
    {
        compteurSecondes += Time.deltaTime;

        if ( compteurSecondes >= nbSecondes)
        {
            compteurSecondes = 0;
           // GameObject sous_marin = GameObject.Find("DeplacementEnemies");

            GameObject torpille = GameObject.Find("bombe_ennemie");


           if (transform.rotation.y != 0)
           {
                GameObject torpilleCopie = Instantiate(GameObject.Find("bombe_ennemie"));
                torpilleCopie.GetComponent<SpriteRenderer>().enabled = true;
                torpilleCopie.transform.Rotate(0, 0, 180);
                torpilleCopie.GetComponent<Rigidbody2D>().AddForce(new Vector2(force, 0), ForceMode2D.Force);
                torpilleCopie.transform.position = new Vector3(transform.position.x + 1.5f, transform.position.y + -0.15f, 0); //Positionner
           }
            if (transform.rotation.y == 0)
            {
                GameObject torpilleCopie = Instantiate(GameObject.Find("bombe_ennemie"));
                torpilleCopie.GetComponent<SpriteRenderer>().enabled = true;
                torpilleCopie.GetComponent<Rigidbody2D>().AddForce(new Vector2(-force, 0), ForceMode2D.Force);
                torpilleCopie.transform.position = new Vector3(transform.position.x + -1.5f, transform.position.y + -0.15f, 0); //Positionner
            }
          
        }
    }
}
