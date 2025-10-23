using UnityEngine;
using TMPro;
using System.Collections;

public class Target : MonoBehaviour
{
    [Header("Scoring Settings")]
    public int baseScore = 10;
    public float distanceMultiplier = 2f;
    public int maxScore = 100;

    [Header("Visual Feedback")]
    public GameObject goalPrefab;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Throwable"))
        {
            // dist de la poz camerei pana la cos
            Vector3 hitPos = other.transform.position;
            float distance = Vector3.Distance(Camera.main.transform.position, hitPos);

            int score = Mathf.Clamp(Mathf.RoundToInt(baseScore + distance * distanceMultiplier), baseScore, maxScore);
            
            // add scorul in ScoreManager
            if (ScoreManager.Instance != null)
                ScoreManager.Instance.AddScore(score);

            if (goalPrefab != null)
            {
                GameObject canvasObj = Instantiate(goalPrefab);

                Canvas mainCanvas = FindObjectOfType<Canvas>();
                if (mainCanvas != null)
                    canvasObj.transform.SetParent(mainCanvas.transform, false);

                TextMeshProUGUI tmp = canvasObj.GetComponentInChildren<TextMeshProUGUI>();
                if (tmp != null)
                    tmp.text = "GOAL"; 

                StartCoroutine(AnimateGoalText(canvasObj, tmp));
            }
        }
    }

    private IEnumerator AnimateGoalText(GameObject canvasObj, TextMeshProUGUI tmp)
    {
        RectTransform rect = tmp.GetComponent<RectTransform>();

        float duration = 1f;
        float elapsed = 0f;

        Vector3 startPos = rect.anchoredPosition;
        Vector3 endPos = startPos + new Vector3(0, 50, 0);
        Vector3 startScale = Vector3.zero;
        Vector3 endScale = Vector3.one;

        Color startColor = tmp.color;
        Color endColor = startColor;
        endColor.a = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            rect.anchoredPosition = Vector3.Lerp(startPos, endPos, t);
            rect.localScale = Vector3.Lerp(startScale, endScale, t);
            tmp.color = Color.Lerp(startColor, endColor, t);

            yield return null;
        }

        Destroy(canvasObj);
    }
}