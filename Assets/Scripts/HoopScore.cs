using UnityEngine;

public class HoopScore : MonoBehaviour
{
    public int score = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Basketball"))
            return;

        score++;

        Debug.Log("BASKET! SCORE: " + score);

        BasketballController basketball =
            other.GetComponent<BasketballController>();

        if (basketball != null)
        {
            basketball.BasketMade();
        }
        else
        {
            Debug.LogError(
                "BasketballController is missing from the basketball!"
            );
        }
    }
}