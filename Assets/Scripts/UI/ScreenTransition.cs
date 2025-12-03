using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

/// <summary>
/// Screen transition manager
/// Handles fade, slide, and other transition effects between screens/scenes
/// </summary>
public class ScreenTransition : MonoBehaviour
{
    #region Singleton
    public static ScreenTransition Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeTransition();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    #endregion

    #region Components
    [Header("Transition Components")]
    [SerializeField] private Canvas transitionCanvas;
    [SerializeField] private Image fadeImage;
    [SerializeField] private CanvasGroup canvasGroup;
    
    [Header("Settings")]
    [SerializeField] private float fadeDuration = 0.5f;
    [SerializeField] private float slideDuration = 0.6f;
    [SerializeField] private Color fadeColor = Color.black;
    
    [Header("Animation Curves")]
    [SerializeField] private AnimationCurve fadeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    [SerializeField] private AnimationCurve slideCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    #endregion

    #region State
    private bool isTransitioning = false;
    private RectTransform fadeRectTransform;
    #endregion

    #region Transition Types
    public enum TransitionType
    {
        Fade,
        SlideLeft,
        SlideRight,
        SlideUp,
        SlideDown,
        FadeAndSlide
    }
    #endregion

    #region Initialization
    private void InitializeTransition()
    {
        // Create transition canvas if not exists
        if (transitionCanvas == null)
        {
            CreateTransitionCanvas();
        }

        // Ensure starts hidden
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
        }

        Debug.Log("ScreenTransition initialized");
    }

    private void CreateTransitionCanvas()
    {
        // Create canvas
        GameObject canvasObj = new GameObject("TransitionCanvas");
        canvasObj.transform.SetParent(transform);
        
        transitionCanvas = canvasObj.AddComponent<Canvas>();
        transitionCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        transitionCanvas.sortingOrder = 999; // On top of everything
        
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        
        canvasGroup = canvasObj.AddComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;

        // Create fade image
        GameObject imageObj = new GameObject("FadeImage");
        imageObj.transform.SetParent(canvasObj.transform, false);
        
        fadeImage = imageObj.AddComponent<Image>();
        fadeImage.color = fadeColor;
        
        fadeRectTransform = fadeImage.GetComponent<RectTransform>();
        fadeRectTransform.anchorMin = Vector2.zero;
        fadeRectTransform.anchorMax = Vector2.one;
        fadeRectTransform.sizeDelta = Vector2.zero;

        Debug.Log("Created TransitionCanvas");
    }
    #endregion

    #region Fade Transitions
    /// <summary>
    /// Fade to black then fade back in
    /// </summary>
    public void FadeTransition(System.Action onMidpoint = null)
    {
        if (!isTransitioning)
        {
            StartCoroutine(FadeTransitionCoroutine(onMidpoint));
        }
    }

    private IEnumerator FadeTransitionCoroutine(System.Action onMidpoint)
    {
        isTransitioning = true;
        
        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = true;
        }

        // Fade out (to black)
        yield return StartCoroutine(FadeOut());

        // Midpoint action (e.g., load scene)
        onMidpoint?.Invoke();

        // Small delay at black screen
        yield return new WaitForSeconds(0.1f);

        // Fade in (from black)
        yield return StartCoroutine(FadeIn());

        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = false;
        }

        isTransitioning = false;
    }

    /// <summary>
    /// Fade out to black
    /// </summary>
    public IEnumerator FadeOut()
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = fadeCurve.Evaluate(elapsed / fadeDuration);
            
            if (canvasGroup != null)
            {
                canvasGroup.alpha = t;
            }

            yield return null;
        }

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
        }
    }

    /// <summary>
    /// Fade in from black
    /// </summary>
    public IEnumerator FadeIn()
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = fadeCurve.Evaluate(elapsed / fadeDuration);
            
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f - t;
            }

            yield return null;
        }

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
        }
    }
    #endregion

    #region Slide Transitions
    /// <summary>
    /// Slide transition in specified direction
    /// </summary>
    public void SlideTransition(TransitionType type, System.Action onMidpoint = null)
    {
        if (!isTransitioning)
        {
            StartCoroutine(SlideTransitionCoroutine(type, onMidpoint));
        }
    }

    private IEnumerator SlideTransitionCoroutine(TransitionType type, System.Action onMidpoint)
    {
        isTransitioning = true;

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
        }

        Vector2 startPos = GetSlideStartPosition(type);
        Vector2 endPos = Vector2.zero;

        // Slide in
        yield return StartCoroutine(SlidePanel(startPos, endPos));

        // Midpoint action
        onMidpoint?.Invoke();
        yield return new WaitForSeconds(0.1f);

        // Slide out (opposite direction)
        startPos = Vector2.zero;
        endPos = GetSlideEndPosition(type);
        yield return StartCoroutine(SlidePanel(startPos, endPos));

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
        }

        isTransitioning = false;
    }

    private IEnumerator SlidePanel(Vector2 from, Vector2 to)
    {
        float elapsed = 0f;

        while (elapsed < slideDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = slideCurve.Evaluate(elapsed / slideDuration);
            
            if (fadeRectTransform != null)
            {
                fadeRectTransform.anchoredPosition = Vector2.Lerp(from, to, t);
            }

            yield return null;
        }

        if (fadeRectTransform != null)
        {
            fadeRectTransform.anchoredPosition = to;
        }
    }

    private Vector2 GetSlideStartPosition(TransitionType type)
    {
        float screenWidth = Screen.width;
        float screenHeight = Screen.height;

        switch (type)
        {
            case TransitionType.SlideLeft:
                return new Vector2(screenWidth, 0);
            case TransitionType.SlideRight:
                return new Vector2(-screenWidth, 0);
            case TransitionType.SlideUp:
                return new Vector2(0, -screenHeight);
            case TransitionType.SlideDown:
                return new Vector2(0, screenHeight);
            default:
                return Vector2.zero;
        }
    }

    private Vector2 GetSlideEndPosition(TransitionType type)
    {
        float screenWidth = Screen.width;
        float screenHeight = Screen.height;

        switch (type)
        {
            case TransitionType.SlideLeft:
                return new Vector2(-screenWidth, 0);
            case TransitionType.SlideRight:
                return new Vector2(screenWidth, 0);
            case TransitionType.SlideUp:
                return new Vector2(0, screenHeight);
            case TransitionType.SlideDown:
                return new Vector2(0, -screenHeight);
            default:
                return Vector2.zero;
        }
    }
    #endregion

    #region Scene Loading
    /// <summary>
    /// Load scene with fade transition
    /// </summary>
    public void LoadSceneWithFade(string sceneName)
    {
        if (!isTransitioning)
        {
            StartCoroutine(LoadSceneWithFadeCoroutine(sceneName));
        }
    }

    /// <summary>
    /// Load scene with fade transition (by index)
    /// </summary>
    public void LoadSceneWithFade(int sceneIndex)
    {
        if (!isTransitioning)
        {
            StartCoroutine(LoadSceneWithFadeCoroutine(sceneIndex));
        }
    }

    private IEnumerator LoadSceneWithFadeCoroutine(string sceneName)
    {
        isTransitioning = true;

        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = true;
        }

        // Fade out
        yield return StartCoroutine(FadeOut());

        // Load scene
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        
        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        // Small delay
        yield return new WaitForSeconds(0.2f);

        // Fade in
        yield return StartCoroutine(FadeIn());

        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = false;
        }

        isTransitioning = false;
    }

    private IEnumerator LoadSceneWithFadeCoroutine(int sceneIndex)
    {
        isTransitioning = true;

        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = true;
        }

        // Fade out
        yield return StartCoroutine(FadeOut());

        // Load scene
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneIndex);
        
        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        // Small delay
        yield return new WaitForSeconds(0.2f);

        // Fade in
        yield return StartCoroutine(FadeIn());

        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = false;
        }

        isTransitioning = false;
    }

    /// <summary>
    /// Load scene with slide transition
    /// </summary>
    public void LoadSceneWithSlide(string sceneName, TransitionType slideType)
    {
        if (!isTransitioning)
        {
            StartCoroutine(LoadSceneWithSlideCoroutine(sceneName, slideType));
        }
    }

    private IEnumerator LoadSceneWithSlideCoroutine(string sceneName, TransitionType slideType)
    {
        isTransitioning = true;

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
        }

        // Slide in
        Vector2 startPos = GetSlideStartPosition(slideType);
        yield return StartCoroutine(SlidePanel(startPos, Vector2.zero));

        // Load scene
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        
        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        yield return new WaitForSeconds(0.2f);

        // Slide out
        Vector2 endPos = GetSlideEndPosition(slideType);
        yield return StartCoroutine(SlidePanel(Vector2.zero, endPos));

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
        }

        isTransitioning = false;
    }
    #endregion

    #region Instant Transitions
    /// <summary>
    /// Set to black (instant)
    /// </summary>
    public void SetBlack()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
        }
    }

    /// <summary>
    /// Set to transparent (instant)
    /// </summary>
    public void SetTransparent()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
        }
    }
    #endregion

    #region Public Getters
    public bool IsTransitioning => isTransitioning;
    public float FadeDuration => fadeDuration;
    public float SlideDuration => slideDuration;
    #endregion

    #region Editor Helpers
    #if UNITY_EDITOR
    [ContextMenu("Test Fade Transition")]
    private void TestFadeTransition()
    {
        FadeTransition(() => Debug.Log("Fade midpoint!"));
    }

    [ContextMenu("Test Slide Left")]
    private void TestSlideLeft()
    {
        SlideTransition(TransitionType.SlideLeft, () => Debug.Log("Slide midpoint!"));
    }

    [ContextMenu("Test Fade Out")]
    private void TestFadeOut()
    {
        StartCoroutine(FadeOut());
    }

    [ContextMenu("Test Fade In")]
    private void TestFadeIn()
    {
        StartCoroutine(FadeIn());
    }
    #endif
    #endregion
}
