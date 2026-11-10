using UnityEngine;
using TMPro;
using System.Collections;

public class TipManager : MonoBehaviour
{
    public static TipManager Instance;

    [Header("UI References")]
    [Tooltip("Drag your TextMeshProUGUI component for the tips here.")]
    public TextMeshProUGUI tipTextComponent;

    [Header("Settings")]
    [Tooltip("How long each tip stays on screen in seconds.")]
    public float tipDisplayDuration = 5f;

    private Coroutine hideTipCoroutine;

    void Awake()
    {
        // Set up a simple Singleton pattern so other scripts can easily call it
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Hide the tip text by default on startup
        if (tipTextComponent != null)
        {
            tipTextComponent.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// Displays a tip message on the screen for the specified duration.
    /// </summary>
    public void ShowTip(string message)
    {
        if (tipTextComponent == null)
        {
            Debug.LogWarning("TipManager: Tip TextMeshProUGUI component is not assigned!");
            return;
        }

        // Set text and make sure it's active
        tipTextComponent.text = message;
        tipTextComponent.gameObject.SetActive(true);

        // If a timer is already running, stop it so the new tip gets the full duration
        if (hideTipCoroutine != null)
        {
            StopCoroutine(hideTipCoroutine);
        }

        // Start countdown to hide the tip
        hideTipCoroutine = StartCoroutine(HideTipAfterDelay(tipDisplayDuration));
    }

    IEnumerator HideTipAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (tipTextComponent != null)
        {
            tipTextComponent.gameObject.SetActive(false);
        }
    }
}