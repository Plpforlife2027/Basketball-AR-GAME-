using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LebronCardInteraction : MonoBehaviour, IPointerClickHandler
{
    private Canvas canvas;

    void Start()
    {
        canvas = GetComponent<Canvas>();

        if (canvas != null && Camera.main != null)
        {
            canvas.worldCamera = Camera.main;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("LEBRON CARD TAPPED!");

        // Make the card slightly larger when tapped
        transform.localScale = Vector3.one * 0.0012f;
    }
}