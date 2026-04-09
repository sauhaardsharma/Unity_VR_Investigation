using UnityEngine;
using System.Collections.Generic;

public class InvestigationManager : MonoBehaviour
{
    public static InvestigationManager Instance;

    [Header("All Evidence Points in Scene")]
    public List<InvestigationPoint> allEvidence;

    [Header("Settings")]
    public int requiredFoundCount = 5;

    private int foundCount = 0;
    public bool CanConclude => foundCount >= requiredFoundCount;

    void Awake()
    {
        Instance = this;
    }

    public void OnEvidenceFound(InvestigationPoint point)
    {
        foundCount++;
        Debug.Log($"Evidence found: {point.evidenceTitle} | Total: {foundCount}/{requiredFoundCount}");
        InvestigationUIManager.Instance?.UpdateProgress(foundCount, requiredFoundCount);

        if (CanConclude)
        {
            InvestigationUIManager.Instance?.ShowConcludeButton();
        }
    }

    public int GetFoundCount() => foundCount;
}