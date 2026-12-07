using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private Transform _checklistParent;
    [SerializeField] private ChecklistItemUI _checklistItemPrefab;
    // Add member variables for all of the Text you'll need to update.
    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private TMP_Text _commonPointsText;
    [SerializeField] private TMP_Text _uncommonPointsText;
    [SerializeField] private TMP_Text _rarePointsText;
    private List<ChecklistItemUI> _checklistItems = new List<ChecklistItemUI>();    

    // ------------------------------------------------------------------------
    public void SetRequiredItems (List<GameObject> items)
    {
        // For every entry in 'items',
        //      create a new ChecklistItemUI GameObject.
        // Set its parent to _checklistParent.
        // Use the correct method in ChecklistItemUI to setup its required item.
        foreach (GameObject item in items)
        {
            ChecklistItemUI checklistItem = Instantiate(_checklistItemPrefab);
            checklistItem.transform.SetParent(_checklistParent, false);
            checklistItem.SetItem(item);
            _checklistItems.Add(checklistItem);
        }

    }

    // ------------------------------------------------------------------------
    public void KickedItem(GameObject item)
    {
        // Find the ChecklistItem in _checklistItems whose required item is the
        //      'item' input for this method.
        // Tell that item we found it!
        foreach (ChecklistItemUI checklistItem in _checklistItems)
        {
            if (checklistItem._requiredItem == item)
            {
                checklistItem.FoundItem();
            }
        }
    }

    // ------------------------------------------------------------------------
    public void UpdatePointsText (int commonPoints, int uncommonPoints, int rarePoints)
    {
        // Update all of the text.
        _commonPointsText.text = "Common: " + commonPoints.ToString();
        _uncommonPointsText.text = "Uncommon: " + uncommonPoints.ToString();
        _rarePointsText.text = "Rare: " + rarePoints.ToString();
    }

    // ------------------------------------------------------------------------
    public void UpdateTimerText (float timeLeft)
    {
        // Update the timer text.
        _timerText.text = Mathf.Max(0f, timeLeft).ToString("F2");
    }
}