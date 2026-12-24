using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class CriticalSuccessEffect : MonoBehaviour
{
    [SerializeField] private Image Image_Swirl;
    [SerializeField] private Image Image_Glow;
    [SerializeField] private Image Prefab_Star;
    [SerializeField] private Transform Parent_Star;
    [SerializeField] private RectTransform Rect_Text;

    [SerializeField] private float Time_Gather = 0.7f;
    [SerializeField] private float Time_Burst = 1.5f;
    [SerializeField] private int Count_Star = 20;
    [SerializeField] private SwirlRibbon[] List_Ribbon;

    [SerializeField] private Image Image_Dim;
    [SerializeField] private float Alpha_Dim = 0.4f;

    private ObjectPooling<Image> _starPool;
    private List<Image> _activeStar = new List<Image>();

    private Vector2[] _velocities;

    private CancellationTokenSource _twinkleCts;

    private void Awake()
    {
        _starPool = new ObjectPooling<Image>(Prefab_Star, Parent_Star, 20, 30);
        InitStar();

        _velocities = new Vector2[Count_Star];

        ResetEffect();
    }

    private void InitStar()
    {
        for (int i = 0; i < Count_Star; i++)
        {
            Image star = _starPool.Get();
            star.gameObject.SetActive(false);

            _activeStar.Add(star);
        }
    }

    public void ResetEffect()
    {
        _twinkleCts?.Cancel();
        _twinkleCts?.Dispose();
        _twinkleCts = null;

        Image_Swirl.enabled = false;
        Image_Glow.enabled = false;
        Rect_Text.gameObject.SetActive(false);
        Image_Dim.enabled = false;

        SetRibbons(0f);

        foreach (Image star in _activeStar)
        {
            star.gameObject.SetActive(false);
        }
    }

    public async UniTask Play()
    {
        var token = this.GetCancellationTokenOnDestroy();
        ResetEffect();

        Image_Swirl.enabled = true;
        Image_Glow.enabled = true;
        Image_Dim.enabled = true;

        for (float t = 0; t < Time_Gather; t += Time.deltaTime)
        {
            float p = t / Time_Gather;
            
            Image_Dim.color = new Color(0f, 0f, 0f, Alpha_Dim * Mathf.SmoothStep(0f, 1f, p));
            SetRibbons(p);
            Set(Image_Swirl, 0.15f, 0f);
            Set(Image_Glow, Mathf.Lerp(0.2f, 0.7f, p), p);

            await UniTask.Yield(PlayerLoopTiming.Update, token);
        }

        Image_Dim.color = new Color(0f, 0f, 0f, Alpha_Dim);

        SetRibbons(1f);
        Rect_Text.gameObject.SetActive(true);

        for (int i = 0; i < Count_Star; i++)
        {
            _activeStar[i].gameObject.SetActive(true);
            _activeStar[i].rectTransform.anchoredPosition = Vector2.zero;
            _activeStar[i].color = Random.value < 0.5f ? new Color(1f, 0.9f, 0.55f) : new Color(0.75f, 0.95f, 0.93f);
            _velocities[i] = Random.insideUnitCircle.normalized * Random.Range(500f, 1400f);
        }

        for (float t = 0; t < Time_Burst; t += Time.deltaTime)
        {
            float p = t / Time_Burst;
            float ease = 1f - (1f - p) * (1f - p) * (1f - p);
            float exit = p;

            foreach (SwirlRibbon ribbon in List_Ribbon)
            {
                ribbon.SetProgress(1f + ribbon.Length * exit);
            }

            Set(Image_Swirl, Mathf.Lerp(0.15f, 1.4f, ease), Mathf.Lerp(1f, 0.6f, p));
            Image_Swirl.rectTransform.localRotation = Quaternion.Euler(0, 0, -540f - 120f * ease);
            Set(Image_Glow, Mathf.Lerp(2.5f, 1.2f, ease), Mathf.Lerp(1f, 0.4f, p));
            Rect_Text.localScale = Vector3.one * Mathf.Lerp(2f, 1f, Mathf.Clamp01(p * 5f));

            for (int i = 0; i < Count_Star; i++)
            {
                RectTransform rect = _activeStar[i].rectTransform;
                _velocities[i] *= Mathf.Exp(-3f * Time.deltaTime);
                _velocities[i] += Vector2.down * (300f * Time.deltaTime);
                rect.anchoredPosition += _velocities[i] * Time.deltaTime;
                rect.localScale = Vector3.one * Mathf.Lerp(1f, 0.7f, p);
            }

            await UniTask.Yield(PlayerLoopTiming.Update, token);
        }

        SetRibbons(0f);
        Rect_Text.localScale = Vector3.one;

        _twinkleCts = CancellationTokenSource.CreateLinkedTokenSource(token);
        Twinkle(_twinkleCts.Token).Forget();
    }

    private void SetRibbons(float progress)
    {
        foreach (SwirlRibbon ribbon in List_Ribbon)
        {
            ribbon.SetProgress(progress);
        }
    }

    private void Set(Image image, float scale, float alpha)
    {
        image.rectTransform.localScale = Vector3.one * scale;
        image.color = new Color(1f, 1f, 1f, alpha);
    }

    private async UniTaskVoid Twinkle(CancellationToken token)
    {
        float time = 0f;

        while (!token.IsCancellationRequested)
        {
            time += Time.deltaTime;

            for (int i = 0; i < Count_Star; i++)
            {
                float wave = Mathf.Sin(time * (4f + i % 5) + i * 1.7f) * 0.5f + 0.5f;
                float spark = wave * wave * wave;

                Image star = _activeStar[i];
                star.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.3f, 1f, spark);

                Color c = star.color;
                c.a = Mathf.Lerp(0.2f, 1f, spark);
                star.color = c;
            }

            float breath = Mathf.Sin(time * 3f);
            Set(Image_Glow, 1.2f + 0.1f * breath, 0.45f + 0.15f * breath);

            float shine = Mathf.Sin(time * 5f) * 0.5f + 0.5f;
            Set(Image_Swirl, 1.4f + 0.06f * shine, Mathf.Lerp(0.35f, 0.9f, shine));
            Image_Swirl.rectTransform.Rotate(0f, 0f, -30f * Time.deltaTime);

            await UniTask.Yield(PlayerLoopTiming.Update, token);
        }
    }
}