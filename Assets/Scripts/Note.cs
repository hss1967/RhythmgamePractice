using UnityEngine;

public class Note : MonoBehaviour
{
    public int laneIndex;
    public double targetTime;
    public double duration;
    public double EndTime => targetTime + duration;
    public bool IsLongNote => duration > 0.001;
    public bool IsHolding { get; private set; }

    private float judgeLineY;
    private float noteSpeed;
    private Transform bodyTransform;
    private SpriteRenderer bodyRenderer;
    private Color baseBodyColor;

    private static Sprite cachedUnitSprite;

    public void Init(int lane, double time, float judgeY, float speed, double noteDuration = 0.0, Color? customAccentColor = null)
    {
        laneIndex = lane;
        targetTime = time;
        duration = noteDuration;
        judgeLineY = judgeY;
        noteSpeed = speed;
        IsHolding = false;

        if (IsLongNote)
        {
            BuildLongNoteVisuals(lane, customAccentColor);
        }

        UpdatePosition();
    }

    public void StartHold()
    {
        IsHolding = true;
        if (bodyRenderer != null)
        {
            Color c = baseBodyColor;
            c.a = 0.82f;
            bodyRenderer.color = c;
        }
        UpdatePosition();
    }

    public void SetSpeed(float newSpeed)
    {
        noteSpeed = Mathf.Max(0.5f, newSpeed);
        if (IsLongNote && !IsHolding && bodyTransform != null)
        {
            float sy = Mathf.Max(0.0001f, Mathf.Abs(transform.lossyScale.y));
            Vector3 bs = bodyTransform.localScale;
            bs.y = (float)(duration * noteSpeed) / sy;
            bodyTransform.localScale = bs;
        }
        UpdatePosition();
    }

    private void BuildLongNoteVisuals(int lane, Color? customAccentColor)
    {
        SpriteRenderer headSr = GetComponent<SpriteRenderer>();
        float headWorldWidth = (headSr != null && headSr.bounds.size.x > 0.01f) ? headSr.bounds.size.x : 1.3f;
        float bodyWorldWidth = headWorldWidth * 0.78f;

        if (customAccentColor.HasValue)
        {
            baseBodyColor = customAccentColor.Value;
            baseBodyColor.a = 0.56f;
        }
        else
        {
            // 4+2 lane default colors: 0=Red, 1&4=White, 2&3=Mint, 5=RoyalBlue
            if (lane == 0)
                baseBodyColor = new Color(0.937f, 0.267f, 0.267f, 0.56f); // #EF4444 Red
            else if (lane == 5)
                baseBodyColor = new Color(0.231f, 0.510f, 0.965f, 0.56f); // #3B82F6 Blue
            else if (lane == 1 || lane == 4)
                baseBodyColor = new Color(0.886f, 0.910f, 0.941f, 0.50f); // #E2E8F0 White/Silver
            else
                baseBodyColor = new Color(0.204f, 0.827f, 0.600f, 0.52f); // #34D399 Mint Emerald
        }

        GameObject bodyObj = new GameObject("LongNoteBody");
        bodyObj.transform.SetParent(transform, false);
        bodyObj.transform.localPosition = Vector3.zero;
        bodyTransform = bodyObj.transform;

        bodyRenderer = bodyObj.AddComponent<SpriteRenderer>();
        bodyRenderer.sprite = GetUnitBottomPivotSprite();
        bodyRenderer.color = baseBodyColor;
        bodyRenderer.sortingOrder = 2;

        float sx = Mathf.Max(0.0001f, Mathf.Abs(transform.lossyScale.x));
        float sy = Mathf.Max(0.0001f, Mathf.Abs(transform.lossyScale.y));
        float fullWorldHeight = (float)(duration * noteSpeed);
        bodyTransform.localScale = new Vector3(bodyWorldWidth / sx, fullWorldHeight / sy, 1f);
    }

    public static Sprite GetUnitBottomPivotSprite()
    {
        if (cachedUnitSprite == null)
        {
            Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            cachedUnitSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0f), 1f);
        }
        return cachedUnitSprite;
    }

    private void Update()
    {
        UpdatePosition();
    }

    private void UpdatePosition()
    {
        if (AudioManager.Instance == null || !AudioManager.Instance.IsPlaying) return;

        double songTime = AudioManager.Instance.EffectiveSongTime;

        if (IsLongNote && IsHolding)
        {
            Vector3 pos = transform.position;
            pos.y = judgeLineY;
            transform.position = pos;

            float remainingHeight = Mathf.Max(0f, (float)((EndTime - songTime) * noteSpeed));
            float sy = Mathf.Max(0.0001f, Mathf.Abs(transform.lossyScale.y));
            if (bodyTransform != null)
            {
                Vector3 bs = bodyTransform.localScale;
                bs.y = remainingHeight / sy;
                bodyTransform.localScale = bs;
            }
        }
        else
        {
            double timeDiff = targetTime - songTime;
            Vector3 pos = transform.position;
            pos.y = judgeLineY + (float)(timeDiff * noteSpeed);
            transform.position = pos;
        }
    }
}
