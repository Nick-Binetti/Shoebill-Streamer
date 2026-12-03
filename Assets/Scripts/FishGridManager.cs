using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// hardcoded singleton script for adding big or small fish or trash to grid inventory
public class FishGridManager : MonoBehaviour
{
    [SerializeField]
    private List<Item> fishOptions;
    [SerializeField]
    private InventoryUI inventoryUI;
    [SerializeField]
    private Text storedText;

    private List<Item> storedFish = new List<Item>();
    private int maxStored = 3;

    public bool FullStore
    {
        get
        {
            return storedFish.Count >= maxStored;
        }
    }

    public static FishGridManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    /// <summary>
    /// stores a fish to be added to the grid the next time it's opened
    /// </summary>
    /// <param name="_index">0 = small fish, 1 = big fish, 2 = trash</param>
    public void StoreCaughtFish(int _index)
    {
        if (fishOptions == null || _index < 0 || _index >= fishOptions.Count)
            return;
        storedFish.Add(Instantiate(fishOptions[_index]));
        UpdateStoredText();
    }

    /// <summary>
    /// adds all stored fish randomly to the grid inventory
    /// </summary>
    public void AddStoredFishToGrid()
    {
        for (int i = 0; i < storedFish.Count; i++)
        {
            inventoryUI.PlaceItemRandomly(storedFish[i]);
        }
        storedFish.Clear();
        UpdateStoredText();
    }

    private void UpdateStoredText()
    {
        storedText.text = "Stored: " + storedFish.Count;
    }
}
