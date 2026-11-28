using DG.Tweening;
using NUnit.Framework;
using OrbitalNine.QRCode;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class scr_GalleryHandler : MonoBehaviour
{

    [SerializeField] private GameObject forwardButton;
    [SerializeField] private GameObject backButton;
    [SerializeField] private GameObject openedImage;
    [SerializeField] private GameObject qrCode;
    [SerializeField] private GameObject qrExit;

    [SerializeField] private GameObject qrDownload;
    [SerializeField] private Sprite[] qrDownloadImages = new Sprite[2];

    [SerializeField] private GameObject imageHolder;
    [SerializeField] private AudioData pageFlip;
    [SerializeField] private float tweenDuration = 0.35f;

    public Texture2D[] images;
    public RawImage[] imageHolders;
    public scr_PhotoHandler photoHandler;



    private int index = 0;
    private int page = 1;

    private int downloadNum = 0;

    private string downloadString;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    #if UNITY_STANDALONE
            qrDownload.GetComponent<Image>().sprite = qrDownloadImages[0];
    #endif
    #if UNITY_WEBGL
            qrDownload.GetComponent<Image>().sprite = qrDownloadImages[1];
    #endif

        photoHandler = FindAnyObjectByType<scr_PhotoHandler>(FindObjectsInactive.Include);
        SetImages();
        UpdateImages();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SwitchPageBack()
    {
        AudioManager.Instance.PlayAtPosition(pageFlip, transform.position);
        index -= 6;
        page--;
        UpdateImages();
    }

    public void SwitchPageForward()
    {
        AudioManager.Instance.PlayAtPosition(pageFlip, transform.position);
        index += 6;
        page++;
        UpdateImages();
    }

    public void OpenImage(RawImage image)
    {
        openedImage.SetActive(true);
        openedImage.GetComponentInChildren<RawImage>().texture = image.texture;
    }

    public void CloseImage()
    {
        openedImage.SetActive(false);
    }

    [DllImport("__Internal")]
    public static extern void DownloadFile(byte[] bytes, int byteLength, string fileName);

    public void DownloadImage(RawImage image)
    {
    #if UNITY_STANDALONE
            OpenQR();
            StartCoroutine(PostImage(((Texture2D)image.texture).EncodeToPNG()));
    #endif

    #if UNITY_WEBGL
        var Bytes = ((Texture2D)image.texture).EncodeToPNG();
            DownloadFile(Bytes, Bytes.Length, "Photo " + downloadNum + ".png");
            //File.WriteAllBytes(Application.dataPath + "/Downloaded Photos/Photo " + downloadNum + ".png", Bytes);
    #endif
    }

    private void SetImages()
    {
        images = new Texture2D[photoHandler.photos.Count(s => s != null)];
        for (int i = 0; i < images.Length; i++)
        {
            images[i] = photoHandler.photos[i];
        }   
    }

    private void UpdateImages()
    {
        // Checks if there's more images than can be placed on the page
        if (images.Length - 1 > index + 5)
        {
            forwardButton.SetActive(true);

            // Sets the images
            for (int i = index; i < index + 6; i++)
            {
                imageHolders[i / page].texture = images[i];
                imageHolders[i / page].color = Color.white;
                imageHolders[i / page].GetComponent<Button>().enabled = true;

                // Plays tween if new
                if (i == photoHandler.newPhoto && photoHandler.cameFromPhoto)
                {
                    photoHandler.cameFromPhoto = false;
                    TweenPhoto(imageHolders[i / page].GetComponent<RectTransform>(), imageHolders[i / page].GetComponent<RectTransform>().localScale);
                }
            }
        }
        else
        {
            forwardButton.SetActive(false);

            int i = 0;

            // Sets as many image holders as there are images to the images
            for (i = i; i < images.Length - index; i++)
            {
                imageHolders[i].texture = images[index + i];
                imageHolders[i].color = Color.white;
                imageHolders[i / page].GetComponent<Button>().enabled = true;

                // Plays tween if new
                if (i == photoHandler.newPhoto && photoHandler.cameFromPhoto)
                {
                    photoHandler.cameFromPhoto = false;
                    TweenPhoto(imageHolders[i / page].GetComponent<RectTransform>(), imageHolders[i / page].GetComponent<RectTransform>().localScale);
                }
            }

            // Turns the rest of the image holders transparent
            for (i = i; i < 6; i++)
            {
                imageHolders[i].texture = null;
                imageHolders[i].color = new Color(1, 1, 1, 0);
                imageHolders[i / page].GetComponent<Button>().enabled = false;
            }
        }

        // Enables back button if past page 1
        if (page > 1) backButton.SetActive(true);
        else backButton.SetActive(false);
    }

    public void CloseQR()
    {
        qrExit.SetActive(false);
        qrCode.SetActive(false);
        imageHolder.SetActive(true);
    }

    private void OpenQR()
    {
        qrCode.SetActive(true);
        qrCode.GetComponentInChildren<QRCodeGenerator>().gameObject.GetComponent<RawImage>().texture = null;
        imageHolder.SetActive(false);
    }

    IEnumerator PostImage(byte[] image)
    {
        WWWForm form = new WWWForm();
        form.AddBinaryData("image", image);

        using (UnityWebRequest www = UnityWebRequest.Post("https://tmper.co/?time=5mins&n=1", form))
        {
            yield return www.SendWebRequest();
            if (www.result != UnityWebRequest.Result.Success)
            {
                print(www.error);
            }
            else
            {
                downloadString = www.downloadHandler.text;
                Debug.Log(downloadString);
                SetupQR();
            }
        }
    }

    private void SetupQR()
    {
        string textToEncode = $"https://tmper.co/{downloadString}";
        Debug.Log(textToEncode);
        qrCode.GetComponentInChildren<QRCodeGenerator>().GenerateQRCode(textToEncode);
        qrExit.SetActive(true);
    }
    private void TweenPhoto(RectTransform rect, Vector3 originalSize)
    {
        rect.localScale = Vector3.zero;
        rect.DOScale(originalSize, tweenDuration)
                .SetEase(Ease.OutBack)
                .SetUpdate(true);
    }
}
