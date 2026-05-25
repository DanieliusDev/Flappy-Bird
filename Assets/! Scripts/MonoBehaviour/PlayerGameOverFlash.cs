using System.Collections;
using UnityEngine;

public class PlayerGameOverFlash : MonoBehaviour
{
    [field: SerializeField]
    public float FlashInterval { get; set; } = 0.1f;
    [field: SerializeField]
    public float FlashDuration { get; set; } = 2f;

    private bool isFlashing = false;
    private SpriteRenderer sr;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (GameManager.Instance.IsGameOver && !isFlashing)
        {
            StartCoroutine(Flash());
        }
    }

    private IEnumerator Flash()
    {
        isFlashing = true;

        float elapsedTime = 0f;

        while (elapsedTime < FlashDuration)
        {
            sr.enabled = !sr.enabled;
            yield return new WaitForSecondsRealtime(FlashInterval);
            elapsedTime += FlashInterval;
        }

        Destroy(gameObject);
    }
}
