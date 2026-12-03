using UnityEngine;

public class TrashToggleable : MonoBehaviour, IVisionToggleable
{
    private Renderer _renderer;
    private Color offColor;

    [SerializeField]
    private int pointValue = -5;

    public bool ShouldDespawn { get; set; } = false;


    private void Awake()
    {
        _renderer = GetComponent<Renderer>();

        offColor = new Color(0.3807206f, 0.4053652f, 0.9685534f); //cornflower blue(underwater effect)
    }

    private void Start()
    {
        // add this to the list of objects that should respond to global toggle
        if (EnhancedVisionManager.Instance != null)
        {
            EnhancedVisionManager.Instance.Add(this);
        }
    }

    public void ToggleEnhancedVision(bool val)
    {
        // turn on or off enhanced vision based on arg
        if (val)
        {
            //top layer fish & trash disappear when enhanced vision is on
            _renderer.enabled = false;
        }
        else
        {
            //top layer fish & trash come back when enhanced vision is off
            _renderer.enabled = true;
            _renderer.material.color = offColor;
        }
    }

    public void OnDestroy()
    {
        // removes this to the list of objects that should respond to global toggle
        //To prevent NullReferenceExceptions when trying to access a sprite renderer that doesn't exist
        if (EnhancedVisionManager.Instance != null)
        {
            EnhancedVisionManager.Instance.Remove(this);
        }

        // destroy without scoring if store is full or reached despawn area
        if (ShouldDespawn || (FishGridManager.Instance != null && FishGridManager.Instance.FullStore))
            return;

        if (GameManager.Instance != null)
        {
            //Decreases time left instead of points
            GameManager.Instance.gameLength += pointValue;
        }
        
        // add to grid inventory
        if (FishGridManager.Instance != null)
        {
            FishGridManager.Instance.StoreCaughtFish(2);
        }
    }
}
