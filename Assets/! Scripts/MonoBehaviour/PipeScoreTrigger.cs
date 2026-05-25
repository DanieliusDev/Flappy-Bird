using UnityEngine;

public class PipeScoreTrigger : MonoBehaviour
{
    [field: SerializeField]
    public float XOffset { get; set; } = 0f;

    private GameObject player;
    private bool scored = false;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    private void Update()
    {
        if (!scored && (transform.position.x + XOffset) < player.transform.position.x)
        {
            scored = true;
            GameManager.Instance.IncrementScore();
        }
    }
}
