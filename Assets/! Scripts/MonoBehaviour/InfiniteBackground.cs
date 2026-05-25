using UnityEngine;

public class InfiniteBackground : MonoBehaviour
{
    [field: SerializeField]
    public OptionalField<float> ScrollSpeed { get; set; } = new(2f);

    private bool nextSpawned = false;

    private void Update()
    {
        if (!nextSpawned && transform.position.x <= 0)
        {
            SpawnNext();
        }

        if (transform.position.x <= -19)
        {
            Destroy(gameObject);
        }

        MoveBackground();
    }

    private void SpawnNext()
    {
        Instantiate(gameObject, new Vector2(19, 0), Quaternion.identity);
        nextSpawned = true;
    }

    private void MoveBackground()
    {
        Vector2 translation = Time.deltaTime * Time.timeScale * Vector2.left;

        if (ScrollSpeed.Enabled)
        {
            translation *= ScrollSpeed.Value;
        } else
        {
            translation *= GameManager.Instance.GameSpeed;
        }

        transform.Translate(translation);
    }
}
