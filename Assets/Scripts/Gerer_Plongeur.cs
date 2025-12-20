using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gerer_Plongeur : MonoBehaviour
{
  

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }



    private void OnTriggerStay2D(Collider2D collision)
    {

        if (collision.transform.name == "sous_marin_joueur")
        {
            if (GameObject.Find("Action").GetComponent<Gerer_Vies>().compteurPlongeur <= 5)
            {
                GameObject.Find("Action").GetComponent<Gerer_Vies>().compteurPlongeur++;
            }
        }


        Destroy(gameObject);
    }

}
