using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class InvestigationUIManager : MonoBehaviour
{
    public static InvestigationUIManager Instance;

    [Header("Panels")]
    public GameObject introPanel;
    public GameObject hudPanel;
    public GameObject tooltipPanel;
    public GameObject concludePanel;
    public GameObject resultPanel;

    [Header("Intro")]
    public TextMeshProUGUI introTitle;
    public TextMeshProUGUI introDescription;

    [Header("HUD")]
    public TextMeshProUGUI progressText;
    public TextMeshProUGUI[] evidenceChecklistItems;

    [Header("Tooltip")]
    public TextMeshProUGUI tooltipTitle;
    public TextMeshProUGUI tooltipDescription;

    [Header("Result")]
    public TextMeshProUGUI resultTitle;
    public TextMeshProUGUI resultDescription;
    public GameObject restartButton;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        introPanel.SetActive(true);
        hudPanel.SetActive(false);
        tooltipPanel.SetActive(false);
        concludePanel.SetActive(false);
        resultPanel.SetActive(false);

        introTitle.text = "Accident Investigation";
        introDescription.text =
            "A worker has been injured at the hydraulic press station.\n\n" +
            "Investigate the scene, find all 5 pieces of evidence,\n" +
            "then identify the root cause of the accident.\n\n" +
            "Use your ray pointer and trigger to inspect objects.";
    }

    public void OnStartButtonPressed()
    {
        introPanel.SetActive(false);
        hudPanel.SetActive(true);
        UpdateProgress(0, 5);
    }

    public void ShowTooltip(string title, string description)
    {
        tooltipPanel.SetActive(true);
        tooltipTitle.text = title;
        tooltipDescription.text = description;
    }

    public void HideTooltip()
    {
        tooltipPanel.SetActive(false);
    }

    public void UpdateProgress(int found, int total)
    {
        progressText.text = $"Evidence Found: {found}/{total}";
    }

    public void UpdateChecklist(int evidenceIndex, string title)
    {
        if (evidenceIndex < evidenceChecklistItems.Length)
        {
            evidenceChecklistItems[evidenceIndex].text = $"✓ {title}";
            evidenceChecklistItems[evidenceIndex].color = Color.green;
        }
    }

    public void ShowConcludeButton()
    {
        concludePanel.SetActive(true);
    }

    public void OnCauseSelected(int optionIndex)
    {
        concludePanel.SetActive(false);
        resultPanel.SetActive(true);

        if (optionIndex == 1)
        {
            resultTitle.text = "✓ Correct!";
            resultTitle.color = Color.green;
            resultDescription.text =
                "You identified the root cause correctly.\n\n" +
                "The removal of the safety guard, combined with the oil spill " +
                "and inadequate PPE, created the conditions for this accident.\n\n" +
                "Investigation Complete.";
            restartButton.SetActive(true);
        }
        else
        {
            resultTitle.text = "✗ Incorrect";
            resultTitle.color = Color.red;
            resultDescription.text =
                "That is not the correct root cause.\n\n" +
                "Review the evidence again and reconsider.\n\n" +
                "Look at what was missing on the machine itself.";
            restartButton.SetActive(false);

            Invoke(nameof(RetryConclusion), 3f);
        }
    }

    void RetryConclusion()
    {
        resultPanel.SetActive(false);
        concludePanel.SetActive(true);
    }

    public void OnRestartButtonPressed()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}