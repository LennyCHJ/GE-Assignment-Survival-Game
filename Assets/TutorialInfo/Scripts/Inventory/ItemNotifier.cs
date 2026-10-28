using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class ItemNotifier : MonoBehaviour
{
    public static ItemNotifier Instance;

    [Header("UI References")]
    public GameObject notificationPrefab; 
    public Transform notificationParent;  

    // Track active notifications by a unique key (ItemName + IsAdded)
    private Dictionary<string, NotificationItem> activeNotifications = new Dictionary<string, NotificationItem>();

    private class NotificationItem
    {
        public GameObject gameObject;
        public TextMeshProUGUI textComponent;
        public Image iconComponent;
        public int currentAmount;
        public float timeRemaining;
        public bool isAdded;
    }

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Update()
    {
        List<string> keys = new List<string>(activeNotifications.Keys);
        foreach (var key in keys)
        {
            var notif = activeNotifications[key];
            notif.timeRemaining -= Time.deltaTime;

            if (notif.timeRemaining <= 0f || notif.gameObject == null)
            {
                if (notif.gameObject != null)
                    Destroy(notif.gameObject);
                
                activeNotifications.Remove(key);
            }
        }
    }

    public void ShowNotification(string itemName, int amount, bool isAdded, Sprite itemIcon)
    {
        if (notificationPrefab == null || notificationParent == null) return;

        // Create a unique key combining the item name and whether it's added or removed
        string dictKey = itemName + "_" + isAdded;

        // If a matching notification for this specific type already exists, combine them!
        if (activeNotifications.ContainsKey(dictKey))
        {
            var existingNotif = activeNotifications[dictKey];
            
            existingNotif.currentAmount += amount;
            existingNotif.timeRemaining = 4f; // Reset the timer back to full duration

            string sign = isAdded ? "+" : "-";
            existingNotif.textComponent.text = $"{sign}{existingNotif.currentAmount} {itemName}";
            
            // Move it to the bottom of the layout group stack
            existingNotif.gameObject.transform.SetAsLastSibling();
            return;
        }

        // Otherwise, create a brand new notification GameObject
        GameObject notifObj = Instantiate(notificationPrefab, notificationParent);
        TextMeshProUGUI notifText = notifObj.GetComponentInChildren<TextMeshProUGUI>();
        
        // Find the image component safely using our fallback logic
        Image notifImage = notifObj.transform.Find("Icon")?.GetComponent<Image>();
        if (notifImage == null) 
        {
            Image[] images = notifObj.GetComponentsInChildren<Image>();
            if (images.Length > 1) 
                notifImage = images[1]; 
            else if (images.Length == 1) 
                notifImage = images[0];
        }

        if (notifText != null)
        {
            string sign = isAdded ? "+" : "-";
            notifText.text = $"{sign}{amount} {itemName}";
            // White for additions, Red for removals
            notifText.color = isAdded ? new Color(1, 1, 1, 1) : new Color(1, 0, 0, 1);
        }

        if (notifImage != null)
        {
            if (itemIcon != null)
            {
                notifImage.enabled = true;
                notifImage.sprite = itemIcon;
                notifImage.color = Color.white;
            }
            else
            {
                notifImage.enabled = false;
            }
        }

        NotificationItem newItem = new NotificationItem
        {
            gameObject = notifObj,
            textComponent = notifText,
            iconComponent = notifImage,
            currentAmount = amount,
            timeRemaining = 4f,
            isAdded = isAdded
        };

        activeNotifications[dictKey] = newItem;
    }
}