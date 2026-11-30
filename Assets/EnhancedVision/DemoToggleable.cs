using UnityEngine;

// demo object that changes color and intensity via enhanced vision manager
public class DemoToggleable : MonoBehaviour, IVisionToggleable
{
    [SerializeField]
    private Color emissionColor = Color.orangeRed;
    [SerializeField]
    private float emissionIntensity = 6.0f;

    private MaterialPropertyBlock propBlock;
    private Renderer _renderer;
    private Color offColor;

    private void Awake()
    {
        propBlock = new MaterialPropertyBlock();
        _renderer = GetComponent<Renderer>();

        // get color to for when enhanced vision is off
        _renderer.GetPropertyBlock(propBlock);
        offColor = propBlock.GetColor("_EmissionColor");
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
        // edit how the material is rendered via property block
        _renderer.GetPropertyBlock(propBlock);

        // turn on or off enhanced vision based on arg
        if (val)
        {
            propBlock.SetColor("_EmissionColor", emissionColor * emissionIntensity);
        }
        else
        {
            propBlock.SetColor("_EmissionColor", offColor);
        }

        // set with the updated values
        _renderer.SetPropertyBlock(propBlock);
    }
}
