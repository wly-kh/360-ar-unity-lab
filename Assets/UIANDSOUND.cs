using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIandSound : MonoBehaviour
{
    public TMP_Text infoBox;

    public AudioClip Marsclip1;
    public AudioClip Marsclip2;
    public AudioClip Marsclip3;

    public AudioClip Earthclip1;
    public AudioClip Earthclip2;
    public AudioClip Earthclip3;

    AudioSource audioSource;

    string UIState = "void"; 
    int infoID = 1; 

    string marsText1 = "Mars is the fourth planet from the Sun and is often called the “Red Planet” because of its reddish appearance, caused by iron oxide (rust) on its surface.";
    string marsText2 = "It has a thin atmosphere made mostly of carbon dioxide and is much colder than Earth. Mars has the largest volcano in the solar system, Olympus Mons, and deep valleys like Valles Marineris.";
    string marsText3 = "Scientists study Mars closely because it may have once had liquid water and could have supported microbial life in the past.";

    string earthText1 = "Earth is the third planet from the Sun and the only known planet to support life. About 71% of its surface is covered by water, with the rest made up of continents and islands.";
    string earthText2 = "It has a protective atmosphere composed mainly of nitrogen and oxygen, which helps regulate temperature and shield life from harmful radiation.";
    string earthText3 = "Earth rotates on its axis once every 24 hours, causing day and night, and orbits the Sun once every 365 days, creating the seasons.";

    void Start()
    {
        audioSource = GetComponent<AudioSource>();     
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, 100))
            {                
                if (hit.transform.tag == "mars")
                {                   
                    UIState = "Mars";
                    infoID = 1;
                    infoBox.text = marsText1;
                    audioSource.Stop();
                    audioSource.PlayOneShot(Marsclip1, 1f);
                }

                if (hit.transform.tag == "earth")
                {
                    UIState = "Earth";
                    infoID = 1;
                    infoBox.text = earthText1;
                    audioSource.Stop();
                    audioSource.PlayOneShot(Earthclip1, 1f);
                }

                if (hit.transform.tag == "marsInfo" || hit.transform.tag == "earthInfo")
                {
                    infoBox.text = "Select a Planet";
                    UIState = "void";
                    audioSource.Stop();
                }
            }
        }
    }

    public void nextButton()
    {
        audioSource.Stop();
        
        if (UIState == "Mars")
        {
            infoID++;
            if (infoID > 3) infoID = 1;

            switch(infoID)
            { 
                case 1:
                    infoBox.text = marsText1;
                    audioSource.PlayOneShot(Marsclip1, 1f);
                    break;
                case 2:
                    infoBox.text = marsText2;
                    audioSource.PlayOneShot(Marsclip2, 1f);
                    break;
                case 3:
                    infoBox.text = marsText3;
                    audioSource.PlayOneShot(Marsclip3, 1f);
                    break;
            }
        }

        if (UIState == "Earth")
        {
            infoID++;
            if (infoID > 3) infoID = 1;

            switch(infoID)
            { 
                case 1:
                    infoBox.text = earthText1;
                    audioSource.PlayOneShot(Earthclip1, 1f);
                    break;
                case 2:
                    infoBox.text = earthText2;
                    audioSource.PlayOneShot(Earthclip2, 1f);
                    break;
                case 3:
                    infoBox.text = earthText3;
                    audioSource.PlayOneShot(Earthclip3, 1f);
                    break;
            }
        }
    }
}