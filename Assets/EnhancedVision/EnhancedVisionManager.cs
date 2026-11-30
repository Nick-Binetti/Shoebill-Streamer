using UnityEngine;
using System.Collections.Generic;

// singleton manager class that calls methods on objects to toggle enhanced visuals
public class EnhancedVisionManager : MonoBehaviour
{
    private List<IVisionToggleable> toggleObjects = new List<IVisionToggleable>();
    public bool EnhancedVisionOn { get; private set; } = false;
    public static EnhancedVisionManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    /// <summary>
    /// Toggles enhanced vision for all objects in the list
    /// </summary>
    /// <param name="val">True to toggle on, false to toggle off</param>
    public void ToggleEnhancedVision(bool val)
    {
        EnhancedVisionOn = val;
        int len = toggleObjects.Count;
        for (int i = 0; i < len; i++)
        {
            toggleObjects[i].ToggleEnhancedVision(val);
        }
    }

    /// <summary>
    /// Add an object to the list of objects whose rendering should change on global toggle
    /// </summary>
    /// <param name="script">interface script of the object to add</param>
    public void Add(IVisionToggleable script)
    {
        toggleObjects.Add(script);
    }

    /// <summary>
    /// Remove an object from the list of objects whose rendering should change on global toggle
    /// </summary>
    /// <param name="script">interface script of the object to remove</param>
    public void Remove(IVisionToggleable script)
    {
        toggleObjects.Remove(script);
    }
}
