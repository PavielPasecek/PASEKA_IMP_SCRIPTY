using System.Collections.Generic;
using UnityEngine;

public class SpecialEffectsService : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    /*1 - otevření portálu, záclony
    2 - přišel protivník*/

    public List<GameObject> effects;


    void VykonatAkci(int current_index)
    {
        switch (current_index)
        {
            case 1:
                effects[0].GetComponent<Animator>().SetTrigger("Play");
                break;
            case 2:
                effects[1].GetComponent<Animator>().SetTrigger("Play");
                break;
            case 3:
                effects[2].GetComponent<Animator>().SetTrigger("Play");
                break;
            case 4:
                foreach (Transform g in effects[1].transform)
                {
                    g.gameObject.GetComponent<Animator>().SetTrigger("Play");
                }
                break;
            case 5:
                effects[2].GetComponent<Animator>().SetTrigger("Play");
                break;
            case 6:
                effects[3].GetComponent<Animator>().SetTrigger("Play");
                break;
            case 7:
                effects[4].GetComponent<Animator>().SetTrigger("Play");
                break;
            case 8:
                effects[5].GetComponent<AudioSource>().Stop();
                break;

        }
    }

    public void PlaySpecialScene(int index)
    {
        VykonatAkci(index);
    }
}
