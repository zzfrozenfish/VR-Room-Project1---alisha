
using UnityEngine;
using TMPro;

public class ContextualTooltip : MonoBehaviour
{
    public GameObject tooltipPanel;
    public TextMeshProUGUI tooltipText;

    private bool taskCompleted = false;

    void Start()
    {
        tooltipPanel.SetActive(false);
    }

    public void ShowTooltip(string message)
    {
        if (taskCompleted)
            return;

        tooltipText.text = message;
        tooltipPanel.SetActive(true);
    }

    public void HideTooltip()
    {
        tooltipPanel.SetActive(false);
    }

    public void CompleteTask()
    {
        taskCompleted = true;
        tooltipPanel.SetActive(false);
    }
}
