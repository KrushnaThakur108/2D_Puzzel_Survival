using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Bomb : MonoBehaviour
{
    [SerializeField] private SpriteRenderer bombSprite;
    [SerializeField] private float explosionDelay = 0.5f;

    private bool isTriggered;

    private bool isExploded = false;

    private void Start()
    {
        bombSprite.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isExploded)
            return;

        if(!collision.CompareTag("Player"))
            return;

        isExploded = true;

        StartCoroutine(Explode());

        Debug.Log("Bomb triggered by player!");

       
    }

    private IEnumerator Explode()
    {
        bombSprite.enabled = true;

        yield return new WaitForSeconds(explosionDelay);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
