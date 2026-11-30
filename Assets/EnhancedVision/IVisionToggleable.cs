// for objects that can have enhanced vision toggled on/off
public interface IVisionToggleable
{
    // scripts implmenting this interface should add themselves to EnhancedVisionManager's
    //      list on Start or as soon as they should start reponding to the global toggle
    
    /// <summary>
    /// Toggles this object's enhanced visuals on or off
    /// </summary>
    /// <param name="val">true to turn enhanced vision on, false to turn off</param>
    public void ToggleEnhancedVision(bool val); 
}
