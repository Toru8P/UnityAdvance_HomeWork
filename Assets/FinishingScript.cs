using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FinishingScript : MonoBehaviour
{
    [SerializeField] private int agentCount;
    private readonly HashSet<string> finished = new();
    
    [SerializeField] private TextMeshProUGUI screenText;

    private void OnTriggerEnter(Collider target)
    {
        int id = target.gameObject.GetInstanceID();
        if (!finished.Add(target.name)) return;

        Debug.Log($"{target.name} reached the finish!");

        if (IsItEnd())
        {
            Debug.Log("All finished!");
            screenText.text = "Done, every Agent in the finish position!";
            screenText.enabled = true;
        }
    }

    private bool IsItEnd()
    {
        return finished.Count == 2;
    }
}
