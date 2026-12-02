using UnityEngine;
using UnityEngine.EventSystems;

public class FishClick : MonoBehaviour, IPointerDownHandler
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        //Eventually connect with grid inventory and potentially add points
        Destroy(gameObject);
    }
}
