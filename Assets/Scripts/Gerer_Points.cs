using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gerer_Points : MonoBehaviour
{
    // Start is called before the first frame update
    public TMPro.TMP_Text texteCompteur;
    public int compteurPoints = 0;

    void Start()
    {
        texteCompteur.text = $"{compteurPoints}";
    }

    void Update()
    {
        texteCompteur.text = $"{compteurPoints}";
    }
}
