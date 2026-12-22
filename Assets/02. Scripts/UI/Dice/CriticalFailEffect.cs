using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class CriticalFailEffect : MonoBehaviour
{
    [SerializeField] private Image Image_StreakRight;
    [SerializeField] private Image Image_StreakLeft;
    [SerializeField] private Image Image_Crack;
    [SerializeField] private Image Image_Flash;

    [SerializeField] private RectTransform Rect_Text;
    [SerializeField] private RectTransform Rect_Shake;

    [SerializeField] private float Time_Streak = 0.35f;
    [SerializeField] private float Time_Burst = 0.3f;
    [SerializeField] private float Power_Shake = 30f;

    [SerializeField] private Image Image_Dim;
    [SerializeField] private float Alpha_Dim = 0.4f;

    private Vector2 _shakeOrigin;

    private void Awake()
    {
        SetFill(Image_StreakRight, Image.OriginHorizontal.Right);
        SetFill(Image_StreakLeft, Image.OriginHorizontal.Left);
        _shakeOrigin = Rect_Shake.anchoredPosition;
        ResetEffect();
    }

    private void SetFill(Image image, Image.OriginHorizontal origin)
    {
        image.type = Image.Type.Filled;
        image.fillMethod = Image.FillMethod.Horizontal;
        image.fillOrigin = (int)origin;
    }

    public void ResetEffect()
    {
        Image_StreakRight.enabled = false;
        Image_StreakLeft.enabled = false;
        Image_Crack.enabled = false;
        Image_Flash.enabled = false;

        Rect_Text.gameObject.SetActive(false);
        Rect_Shake.anchoredPosition = _shakeOrigin;

        Image_Dim.enabled = false;
    }

    public async UniTask Play()
    {
        var token = this.GetCancellationTokenOnDestroy();
        ResetEffect();

        Image_StreakRight.enabled = true;
        Image_StreakLeft.enabled = true;
        Image_Dim.enabled = true;

        for (float t = 0; t < Time_Streak; t += Time.deltaTime)
        {
            float p = t / Time_Streak;
            Image_StreakRight.fillAmount = Image_StreakLeft.fillAmount = 0.5f * p * p;
            Image_Dim.color = new Color(0f, 0f, 0f, Alpha_Dim * Mathf.SmoothStep(0f, 1f, p));

            await UniTask.Yield(PlayerLoopTiming.Update, token);
        }

        Image_Dim.color = new Color(0f, 0f, 0f, Alpha_Dim);

        Image_StreakRight.enabled = false;
        Image_StreakLeft.enabled = false;
        Image_Crack.enabled = true;
        Image_Flash.enabled = true;

        Rect_Text.gameObject.SetActive(true);

        for (float t = 0; t < Time_Burst; t += Time.deltaTime)
        {
            float p = t / Time_Burst;
            float pop = Mathf.Clamp01(p * 3f);

            Image_Crack.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.85f, 1f, pop);
            Rect_Text.localScale = Vector3.one * Mathf.Lerp(2.5f, 1f, pop);
            Image_Flash.color = new Color(1, 1, 1, Mathf.Clamp01(1f - p * 2f));
            Rect_Shake.anchoredPosition = _shakeOrigin + Random.insideUnitCircle * Power_Shake * (1f - p);
            await UniTask.Yield(PlayerLoopTiming.Update, token);
        }

        Image_Crack.rectTransform.localScale = Vector3.one;
        Rect_Text.localScale = Vector3.one;
        Image_Flash.enabled = false;
        Rect_Shake.anchoredPosition = _shakeOrigin;
    }
}
