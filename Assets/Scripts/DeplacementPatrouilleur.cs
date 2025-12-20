using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
    }
    public float nbSecondes = 18;
    private float compteurSecondes = 0;
    public float force = 100;

    // Update is called once per frame
    void Update()
    {
        compteurSecondes += Time.deltaTime;
        if (compteurSecondes >= nbSecondes)
        {
            GameObject PatrouilleurCopie = Instantiate(GameObject.Find("patrouilleur"));
            PatrouilleurCopie.GetComponent<SpriteRenderer>().enabled = true;
            PatrouilleurCopie.transform.position = new Vector3(11, 2.34f, 0); //Positionner
            PatrouilleurCopie.GetComponent<Rigidbody2D>().AddForce(new Vector2(force * -1, 0), ForceMode2D.Force);
            compteurSecondes = 0;
        }
    }
}
