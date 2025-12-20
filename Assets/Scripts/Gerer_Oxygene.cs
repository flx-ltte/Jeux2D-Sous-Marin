using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Gerer_Oxygene : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
       
    }


    public float compteurSecondes = 30f;
    public bool sousLeau = false;

    // Update is called once per frame
    void Update()
    {
        GameObject sous_marin = GameObject.Find("sous_marin_joueur");

        if (sous_marin.transform.position.y >= 2.215f)
        {
            sousLeau = false ;
            if (compteurSecondes < 30f)
            {
                compteurSecondes += 4f * Time.deltaTime;
            }
        } 
        if(sous_marin.transform.position.y < 2.215f)
        {
            sousLeau = true;
        }
        if (sousLeau == true && compteurSecondes >= 0)
        {
            compteurSecondes -= Time.deltaTime;
            if (compteurSecondes < 0)
            {  
                compteurSecondes = 0;
            }
        }
        GameObject slider = GameObject.Find("Slider");
        slider.GetComponent<Slider>().value = compteurSecondes;

    }
}
