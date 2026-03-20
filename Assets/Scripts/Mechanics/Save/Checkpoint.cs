using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private SaveManager saveManager;   // Access to the save manager

    private SpriteRenderer sRend;

    private void Awake()
    {
        sRend = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            // Player trigger checkpoint
            sRend.color = Color.green;

            // Save my progress
            saveManager.SaveGame(other.transform.position);

            Debug.Log("Checkpoint reached!");
        }
    }
}
