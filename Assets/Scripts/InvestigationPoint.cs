using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.Events;

public class InvestigationPoint : MonoBehaviour
{
    [Header("Evidence Info")]
    public string evidenceTitle = "Evidence";
    public string evidenceDescription = "Description of this evidence.";
    public int evidenceID;

    [Header("Interaction")]
    public float interactionRange = 3f;

    [Header("State")]
    public bool isFound = false;

    [Header("Visuals")]
    public GameObject highlightEffect;
    public GameObject foundIndicator;

    [Header("Events")]
    public UnityEvent onFound;

    private Camera mainCam;

    void Awake()
    {
        mainCam = Camera.main;

        var simple = GetComponent<XRSimpleInteractable>();
        var grab = GetComponent<XRGrabInteractable>();

        if (simple != null)
        {
            simple.selectEntered.AddListener(OnSelected);
            simple.hoverEntered.AddListener(OnHoverEnter);
            simple.hoverExited.AddListener(OnHoverExit);
        }
        if (grab != null)
        {
            grab.selectEntered.AddListener(OnSelected);
            grab.hoverEntered.AddListener(OnHoverEnter);
            grab.hoverExited.AddListener(OnHoverExit);
        }

        if (foundIndicator) foundIndicator.SetActive(false);
        if (highlightEffect) highlightEffect.SetActive(false);
    }

    private bool IsInRange()
    {
        if (mainCam == null) return false;
        float dist = Vector3.Distance(mainCam.transform.position, transform.position);
        return dist <= interactionRange;
    }

    private void OnHoverEnter(HoverEnterEventArgs args)
    {
        if (isFound || !IsInRange()) return;
        if (highlightEffect) highlightEffect.SetActive(true);
        InvestigationUIManager.Instance?.ShowTooltip(evidenceTitle, "Press Trigger to Inspect");
    }

    private void OnHoverExit(HoverExitEventArgs args)
    {
        if (highlightEffect) highlightEffect.SetActive(false);
        InvestigationUIManager.Instance?.HideTooltip();
    }

    private void OnSelected(SelectEnterEventArgs args)
    {
        if (isFound || !IsInRange()) return;
        MarkAsFound();
    }

    public void MarkAsFound()
    {   
        InspectCameraEffect.Instance?.PlayInspectEffect(transform.position);

        isFound = true;
        if (highlightEffect) highlightEffect.SetActive(false);
        if (foundIndicator) foundIndicator.SetActive(true);
        InvestigationUIManager.Instance?.ShowTooltip(evidenceTitle, evidenceDescription);
        InvestigationUIManager.Instance?.UpdateChecklist(evidenceID, evidenceTitle);
        InvestigationManager.Instance?.OnEvidenceFound(this);
        onFound?.Invoke();
    }
}