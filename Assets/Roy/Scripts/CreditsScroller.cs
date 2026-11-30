using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class CreditsScroller : MonoBehaviour
{
    [SerializeField] private RectTransform _creditsContainer;
    [SerializeField] private float _scrollSpeed = 50f;
    [SerializeField] private string _mainMenuScene = "MainMenu";
    private float _endY;

    void Start()
    {
        _endY = _creditsContainer.rect.height + Screen.height;
        StartCoroutine(ScrollCredits());
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) { SceneManager.LoadScene(_mainMenuScene); }
    }

    IEnumerator ScrollCredits()
    {
        while (_creditsContainer.anchoredPosition.y < _endY)
        {
            _creditsContainer.anchoredPosition += Vector2.up * _scrollSpeed * Time.deltaTime;
            yield return null;
        }

        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(_mainMenuScene);
    }
}
