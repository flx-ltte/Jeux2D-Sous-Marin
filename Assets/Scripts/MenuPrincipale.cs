using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipale : MonoBehaviour
{

    public void BoutonJouer()
    {
        SceneManager.LoadScene("Jeu");
    }

    public void BoutonQuitter()
    {
        Application.Quit();
    }
}
