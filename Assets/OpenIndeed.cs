using System;
using System.Collections;
using UnityEngine;

public class OpenIndeed : MonoBehaviour
{

    IEnumerator Start()
    {
        yield return new WaitForSeconds(0.5f);
        Application.OpenURL("https://www.linkedin.com/jobs/game-developer-jobs/");
    }
    [SerializeField] private SpriteRenderer spriteRenderer;
    private void OnMouseOver()
    {
        spriteRenderer.color = Color.grey;
        float scale = 0.6f;
        transform.localScale = new Vector3(scale, scale, scale);
    }

    private void OnMouseExit()
    {
        spriteRenderer.color = Color.white;
        float scale = 0.5f;
        transform.localScale = new Vector3(scale, scale, scale);
    }

    void OnMouseDown()
    {
        float color = 0.25f;
        spriteRenderer.color = new Color(color, color, color, 1f);
        float scale = 0.5f;
        transform.localScale = new Vector3(scale, scale, scale);
        Application.OpenURL("https://www.linkedin.com/jobs/game-developer-jobs/");
    }
}
