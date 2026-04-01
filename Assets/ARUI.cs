using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ARUI : MonoBehaviour
{
    public List<string> infoText = new List<string>();
    public List<AudioClip> infoAudio = new List<AudioClip>();
    public List<Texture2D> imageList = new List<Texture2D>();

    public Canvas canvas;
    public TMP_Text infoBox;
    public RawImage rawImage;

    AudioSource _audioSource;

    bool earthScaled = false;
    Vector3 earthScaleOg;

    bool marsScaled = false;
    Vector3 marsScaleOg;

    string UIState = "void";
    int infoPointer = -1;

    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
        if (canvas != null) canvas.enabled = false;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, 100))
            {
                if (hit.transform.CompareTag("Earth"))
                {
                    UIState = "Earth";
                    displayCanvas();
                    infoPointer = 0;
                    displayAndPlayInfo();
                    
                    if (!earthScaled)
                    {
                        earthScaled = true;
                        earthScaleOg = hit.transform.localScale;
                        hit.transform.localScale = earthScaleOg * 1.2f;
                    }
                }
                else if (hit.transform.CompareTag("Mars"))
                {
                    UIState = "Mars";
                    displayCanvas();
                    infoPointer = 3;
                    displayAndPlayInfo();

                    if (!marsScaled)
                    {
                        marsScaled = true;
                        marsScaleOg = hit.transform.localScale;
                        hit.transform.localScale = marsScaleOg * 1.2f;
                    }
                }
            }
            else
            {
                ResetScales();
            }
        }
    }

    void ResetScales()
    {
        if (earthScaled)
        {
            GameObject earthObj = GameObject.FindGameObjectWithTag("Earth");
            if (earthObj != null) earthObj.transform.localScale = earthScaleOg;
            earthScaled = false;
        }
        if (marsScaled)
        {
            GameObject marsObj = GameObject.FindGameObjectWithTag("Mars");
            if (marsObj != null) marsObj.transform.localScale = marsScaleOg;
            marsScaled = false;
        }
    }

    void displayAndPlayInfo()
    {
        if (infoPointer >= 0 && infoPointer < infoText.Count)
        {
            infoBox.text = infoText[infoPointer];
            
            if (_audioSource.isPlaying) _audioSource.Stop();
            
            if (infoPointer < infoAudio.Count && infoAudio[infoPointer] != null)
                _audioSource.PlayOneShot(infoAudio[infoPointer], 1f);

            if (infoPointer < imageList.Count && imageList[infoPointer] != null)
                rawImage.texture = imageList[infoPointer];
        }
    }

    public void nextInfo()
    {
        if (UIState == "Earth")
        {
            if (infoPointer < 2) infoPointer++;
            else infoPointer = 0;
        }
        else if (UIState == "Mars")
        {
            if (infoPointer < 5) infoPointer++;
            else infoPointer = 3;
        }
        displayAndPlayInfo();
    }

    public void lastInfo()
    {
        if (UIState == "Earth")
        {
            if (infoPointer > 0) infoPointer--;
            else infoPointer = 2;
        }
        else if (UIState == "Mars")
        {
            if (infoPointer > 3) infoPointer--;
            else infoPointer = 5;
        }
        displayAndPlayInfo();
    }

    public void displayCanvas()
    {
        if (canvas != null) canvas.enabled = true;
    }

    public void hideCanvas()
    {
        if (canvas != null) canvas.enabled = false;
        if (_audioSource.isPlaying) _audioSource.Stop();
        ResetScales();
        UIState = "void";
    }
}