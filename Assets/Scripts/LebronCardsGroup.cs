using UnityEngine;

public class LeBronCardsGroup : MonoBehaviour
{
    public GameObject[] cards;

    public void ShowAllCards()
    {
        foreach (GameObject card in cards)
        {
            if (card != null)
            {
                card.SetActive(true);

                CanvasGroup canvasGroup = card.GetComponent<CanvasGroup>();

                if (canvasGroup != null)
                {
                    canvasGroup.alpha = 1f;
                    canvasGroup.interactable = true;
                    canvasGroup.blocksRaycasts = true;
                }
            }
        }

        Debug.Log("ALL LEBRON CARDS REVEALED!");
    }

    public void HideAllCards()
    {
        foreach (GameObject card in cards)
        {
            if (card != null)
            {
                CanvasGroup canvasGroup = card.GetComponent<CanvasGroup>();

                if (canvasGroup != null)
                {
                    canvasGroup.alpha = 0f;
                    canvasGroup.interactable = false;
                    canvasGroup.blocksRaycasts = false;
                }

                // Keep the original card active so its reaction script
                // can still control it.
                if (card != null)
                {
                    card.SetActive(false);
                }
            }
        }

        Debug.Log("ALL LEBRON CARDS HIDDEN!");
    }
}