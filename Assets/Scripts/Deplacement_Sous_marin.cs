using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Deplacement_Sous_marin : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    public float vitesse;
    public bool droite = true;
    void Update()
    {
        //deplacement sous marin
        Vector3 position = new Vector3();
        if (Input.GetKey(KeyCode.RightArrow))
        {
            if (droite == false) 
            {
                transform.Rotate(0, -180, 0);
            }
            droite = true;
            position.x += (vitesse / 100) * (300 * Time.deltaTime)  ;
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            if (droite == true)
            {
                transform.Rotate(0, 180, 0);
            }
            droite = false;
            position.x -= (vitesse / 100) * (300 * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.UpArrow))
        {
            position.y += (vitesse / 100) * (300 * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            position.y -= (vitesse / 100) * (300 * Time.deltaTime);
        }
        transform.position += position;

        //Limite de la map
        if (transform.position.y <= -2.75f)
        {
            transform.position = new Vector3(transform.position.x, -2.75f, 0);
        }
        if (transform.position.y >= 2.32f)
        {

            transform.position = new Vector3(transform.position.x, 2.32f, 0);
        }
        if (transform.position.x <= -8.6f)
        {
            transform.position = new Vector3(-8.6f, transform.position.y, 0);
        }
        if (transform.position.x >= 8.6f)
        {
            transform.position = new Vector3(8.6f, transform.position.y, 0);
        }


    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.name == "bombe_ennemie(Clone)")
        {
            GameObject.Find("Action").GetComponent<Gerer_Vies>().collisionEnnemi = true;
            Destroy(collision.gameObject);
        }
    }

}
