using System;
using System.Collections;
using Hopeless.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Hopeless.UI
{
    /// <summary>
    /// Full-screen story pages with a typewriter effect: at the start of a chapter and, if the level
    /// has an ending, before it finishes. The game is frozen meanwhile (GameState.Story).
    /// The button first completes the sentence being typed, then turns the page.
    /// </summary>
    [RequireComponent(typeof(UIPanel))]
    public class StoryCardUI : MonoBehaviour
    {
        [SerializeField] GameStateManager gameState;
        [SerializeField] Text titleText;
        [SerializeField] Text pageText;
        [SerializeField] Button nextButton;
        [SerializeField] string chapterTitle;
        [SerializeField, TextArea] string[] introPages;
        [SerializeField, TextArea] string[] outroPages;
        [SerializeField] float charactersPerSecond = 45f;

        UIPanel panel;
        string[] pages;
        int page;
        Action onFinished;
        Coroutine typing;

        void Awake()
        {
            panel = GetComponent<UIPanel>();
            nextButton.onClick.AddListener(Next);
        }

        void OnEnable() { if (outroPages.Length > 0) gameState.OnOutro += PlayOutro; }
        void OnDisable() { if (outroPages.Length > 0) gameState.OnOutro -= PlayOutro; }

        void Start()
        {
            // "Bölümü yeniden başlat" should not make the player read everything again.
            if (introPages.Length == 0 || SceneLoader.IsReload) return;
            gameState.BeginStory();
            Play(chapterTitle, introPages, gameState.EndStory);
        }

        void PlayOutro() => Play("", outroPages, gameState.FinishLevel);

        void Play(string title, string[] newPages, Action finished)
        {
            titleText.text = title;
            pages = newPages;
            onFinished = finished;
            panel.Show();
            ShowPage(0);
        }

        void ShowPage(int index)
        {
            page = index;
            typing = StartCoroutine(Type(pages[page]));
        }

        void Next()
        {
            if (!panel.IsVisible) return;
            if (typing != null)
            {
                StopCoroutine(typing);
                typing = null;
                pageText.text = pages[page];
            }
            else if (page + 1 < pages.Length)
            {
                ShowPage(page + 1);
            }
            else
            {
                panel.Hide();
                onFinished();
            }
        }

        IEnumerator Type(string text)
        {
            // Unscaled time, because the game is frozen. Hidden letters stay in the text (transparent),
            // so lines don't jump around while typing.
            for (float shown = 0f; shown < text.Length; shown += charactersPerSecond * Time.unscaledDeltaTime)
            {
                int n = (int)shown;
                pageText.text = text.Substring(0, n) + "<color=#00000000>" + text.Substring(n) + "</color>";
                yield return null;
            }
            pageText.text = text;
            typing = null;
        }
    }
}
