using UnityEngine;

public class PipeMovement : MonoBehaviour
{
    void Update()
    {
        if (GameManager.Instance.IsGameOver) return;

        transform.Translate(GameManager.Instance.GameSpeed * Time.deltaTime * Time.timeScale * Vector2.left);
    }
}
