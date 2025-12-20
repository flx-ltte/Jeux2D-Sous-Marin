using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Supprimer_Objet : MonoBehaviour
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


        // Détruit l'objet avec lequel la collision a eu lieu
        Destroy(collision.gameObject);

    }
}
