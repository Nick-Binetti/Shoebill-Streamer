using UnityEngine;
using UnityEngine.EventSystems;

public class FishClick : MonoBehaviour, IPointerDownHandler
{
    public void OnPointerDown(PointerEventData eventData)
    {
        //Eventually connect with grid inventory and potentially add points
        Destroy(gameObject);
    }
}
