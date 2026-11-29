using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class scr_UIHandler : MonoBehaviour
{
    public GameObject ChoiceContainer;
    public GameObject Overlay;
    public GameObject RoofViewButton;
    public GameObject RoofViewButton2;
    public RectTransform PhotoButton;
    public GameObject Tray;
    public bool RoofViewButtonOn = true;

    [Header("Animation Settings")]
    public RectTransform trayRectTransform;       // Assign your Tray's RectTransform in the Inspector
    public Vector2 trayHiddenPosition;            // Off-screen position (e.g., bottom or side)
    public Vector2 trayVisiblePosition = Vector2.zero; // On-screen position
    public float animationDuration = 0.3f;


    public Slider ScaleSlider;
    private bool isSliderBeingDragged = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

   

    // Update is called once per frame
    void Update()
    {
        if (RoofViewButtonOn)
        {
            RoofViewButton.SetActive(true);
            RoofViewButton2.SetActive(true);
        }
        else
        {
            RoofViewButton.SetActive(false);
            RoofViewButton2.SetActive(false);
        }
    }

    public void ChooseObject(scr_EnvironmentObjects ObjectName)
    {  
        ChoiceContainer.SetActive(false);
        FindAnyObjectByType<scr_CutoutShape>().EnvironmentObject = ObjectName;
        GameManager.s_Instance.TutorialHandler.GetComponent<scr_Tutorial>().ShowCutoutTutorial();
    }

    public void EnableScaleSlider()
    {
        GameManager.s_Instance.TutorialHandler.GetComponent<scr_Tutorial>().ShowEditObjectTutorial();
        ScaleSlider.gameObject.SetActive(true);
    }

    public void ReActivateCamera()
    {
        GameManager.s_Instance.UiTransitionCameraReset();
        Debug.Log("wasd");
    }

    public void OverlayChange(bool b)
    {
        CanvasGroup canvasGroup = Overlay.GetComponent<CanvasGroup>();

        if (b)
        {
            Overlay.SetActive(true);
            if (canvasGroup != null)
            {
                canvasGroup.DOKill();
                canvasGroup.DOFade(1f, animationDuration);
            }
        }
        else
        {
            if (canvasGroup != null)
            {
                canvasGroup.DOKill();
                canvasGroup.DOFade(0f, animationDuration).OnComplete(() =>
                {
                    Overlay.SetActive(false);
                });
            }
            else
            {
                Overlay.SetActive(false);
            }
        }
    }

    public void TrayOpenClose(bool b)
    {
        if (trayRectTransform == null && Tray != null)
        {
            trayRectTransform = Tray.GetComponent<RectTransform>();
        }

        if (b)
        {
            // 1. Enable GameObject first so it's visible
            Tray.SetActive(true);
            Tray.GetComponent<scr_Tray>().SetObjectSprite();

            // 2. Kill active tweens and slide in
            trayRectTransform.DOKill();
            trayRectTransform.DOAnchorPos(trayVisiblePosition, animationDuration).SetEase(Ease.OutQuad);
        }
        else
        {
            // 1. Kill active tweens, slide out, then set inactive on completion
            trayRectTransform.DOKill();
            trayRectTransform.DOAnchorPos(trayHiddenPosition, animationDuration).SetEase(Ease.InQuad).OnComplete(() =>
            {
                Tray.SetActive(false);
            });
        }
    }
}
