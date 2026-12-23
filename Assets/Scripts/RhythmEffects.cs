using System.Collections.Generic;
using UnityEngine;

public class RhythmEffects : MonoBehaviour
{
    private class AnimParticle
    {
        public GameObject go;
        public SpriteRenderer sr;
        public Vector3 velocity;
        public float elapsed;
        public float duration;
        public float startScale;
        public float endScale;
        public Color baseColor;
        public bool isTrail;
    }

    private readonly List<AnimParticle> activeParticles = new List<AnimParticle>(64);
    private readonly GameObject[] holdGlows = new GameObject[6];
    private readonly SpriteRenderer[] holdGlowRenderers = new SpriteRenderer[6];

    private SpriteRenderer leftEdgeGlow;
    private SpriteRenderer rightEdgeGlow;
    private int currentShift = 0;

    private static Sprite cachedRingSprite;
    private static Sprite cachedGlowSprite;
    private static Sprite cachedSolidSprite;

    private static readonly Color ColRed  = new Color(0.937f, 0.267f, 0.267f, 1f); // #EF4444
    private static readonly Color ColBlue = new Color(0.231f, 0.510f, 0.965f, 1f); // #3B82F6
    private static readonly Color ColCyan = new Color(0.220f, 0.741f, 0.973f, 1f); // #38BDF8

    public void InitShiftEdges(Transform activeGearFrame)
    {
        if (activeGearFrame == null || leftEdgeGlow != null) return;

        // Visible gear edges are at local x = +-2.96
        leftEdgeGlow = CreateEdgeBar("LeftShiftEdgeGlow", activeGearFrame, -2.96f, ColRed);
        rightEdgeGlow = CreateEdgeBar("RightShiftEdgeGlow", activeGearFrame, 2.96f, ColBlue);
    }

    private SpriteRenderer CreateEdgeBar(string name, Transform parent, float localX, Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = new Vector3(localX, 0f, 0f);
        go.transform.localScale = new Vector3(0.11f, 10.1f, 1f);

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = GetSolidSprite();
        Color c = color;
        c.a = 0f;
        sr.color = c;
        sr.sortingOrder = 4;
        return sr;
    }

    public void OnShiftChanged(Transform activeGearFrame, int newShift, int prevShift)
    {
        currentShift = newShift;
        if (activeGearFrame == null) return;

        // Spawn a subtle directional slide-trail ghost at the previous gear position
        Color trailColor = (newShift < 0) ? ColRed : (newShift > 0 ? ColBlue : ColCyan);
        trailColor.a = 0.16f;

        var go = new GameObject("ShiftTrailGhost");
        go.transform.position = activeGearFrame.position;
        go.transform.localScale = new Vector3(5.92f, 10.1f, 1f);

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = GetSolidSprite();
        sr.color = trailColor;
        sr.sortingOrder = -1;

        activeParticles.Add(new AnimParticle
        {
            go = go,
            sr = sr,
            velocity = Vector3.zero,
            elapsed = 0f,
            duration = 0.15f,
            startScale = 1f,
            endScale = 1f,
            baseColor = trailColor,
            isTrail = true
        });
    }

    public void SpawnHitEffect(Vector3 pos, Color color, bool isPerfect)
    {
        // 1. Expanding Hit Ring
        var ringGo = new GameObject("HitRing");
        ringGo.transform.position = new Vector3(pos.x, pos.y, 0f);
        ringGo.transform.localScale = Vector3.one * 0.45f;

        var ringSr = ringGo.AddComponent<SpriteRenderer>();
        ringSr.sprite = GetRingSprite();
        Color ringCol = color;
        ringCol.a = isPerfect ? 0.95f : 0.70f;
        ringSr.color = ringCol;
        ringSr.sortingOrder = 5;

        activeParticles.Add(new AnimParticle
        {
            go = ringGo,
            sr = ringSr,
            velocity = Vector3.zero,
            elapsed = 0f,
            duration = 0.22f,
            startScale = 0.45f,
            endScale = isPerfect ? 1.55f : 1.25f,
            baseColor = ringCol
        });

        // 2. Soft Center Flash
        var flashGo = new GameObject("HitFlash");
        flashGo.transform.position = new Vector3(pos.x, pos.y, 0f);
        flashGo.transform.localScale = Vector3.one * 0.65f;

        var flashSr = flashGo.AddComponent<SpriteRenderer>();
        flashSr.sprite = GetGlowSprite();
        Color flashCol = Color.Lerp(color, Color.white, 0.35f);
        flashCol.a = isPerfect ? 0.72f : 0.45f;
        flashSr.color = flashCol;
        flashSr.sortingOrder = 5;

        activeParticles.Add(new AnimParticle
        {
            go = flashGo,
            sr = flashSr,
            velocity = Vector3.zero,
            elapsed = 0f,
            duration = 0.14f,
            startScale = 0.65f,
            endScale = 1.25f,
            baseColor = flashCol
        });

        // 3. Mini Sparks (5 crisp particles fanning upward/outward)
        int sparkCount = isPerfect ? 6 : 4;
        for (int i = 0; i < sparkCount; i++)
        {
            float angleDeg = Mathf.Lerp(25f, 155f, (sparkCount > 1) ? (float)i / (sparkCount - 1) : 0.5f)
                             + Random.Range(-10f, 10f);
            float rad = angleDeg * Mathf.Deg2Rad;
            float speed = Random.Range(2.4f, 4.4f);

            var spGo = new GameObject("HitSpark");
            spGo.transform.position = new Vector3(pos.x + Random.Range(-0.22f, 0.22f), pos.y, 0f);
            spGo.transform.localScale = Vector3.one * 0.18f;

            var spSr = spGo.AddComponent<SpriteRenderer>();
            spSr.sprite = GetGlowSprite();
            Color spCol = Color.Lerp(color, Color.white, 0.25f);
            spCol.a = 0.95f;
            spSr.color = spCol;
            spSr.sortingOrder = 6;

            activeParticles.Add(new AnimParticle
            {
                go = spGo,
                sr = spSr,
                velocity = new Vector3(Mathf.Cos(rad) * speed, Mathf.Sin(rad) * speed, 0f),
                elapsed = 0f,
                duration = Random.Range(0.20f, 0.28f),
                startScale = 0.20f,
                endScale = 0.03f,
                baseColor = spCol
            });
        }
    }

    public void UpdateHoldGlow(int lane, bool active, Vector3 pos, Color color)
    {
        if (lane < 0 || lane >= holdGlows.Length) return;

        if (!active)
        {
            if (holdGlows[lane] != null && holdGlows[lane].activeSelf)
                holdGlows[lane].SetActive(false);
            return;
        }

        if (holdGlows[lane] == null)
        {
            var go = new GameObject($"HoldGlow_{lane}");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = GetGlowSprite();
            sr.sortingOrder = 5;
            holdGlows[lane] = go;
            holdGlowRenderers[lane] = sr;
        }

        if (!holdGlows[lane].activeSelf)
            holdGlows[lane].SetActive(true);

        float pulse = 0.90f + 0.18f * Mathf.Sin(Time.time * 24f);
        holdGlows[lane].transform.position = new Vector3(pos.x, pos.y, 0f);
        holdGlows[lane].transform.localScale = new Vector3(1.15f * pulse, 0.85f * pulse, 1f);

        Color c = Color.Lerp(color, Color.white, 0.25f);
        c.a = 0.62f + 0.14f * Mathf.Sin(Time.time * 24f);
        holdGlowRenderers[lane].color = c;
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        // Smooth Shift Edge Glow
        if (leftEdgeGlow != null)
        {
            Color lc = leftEdgeGlow.color;
            float targetA = (currentShift < 0) ? 0.92f : 0f;
            lc.a = Mathf.MoveTowards(lc.a, targetA, dt * 7f);
            leftEdgeGlow.color = lc;
        }
        if (rightEdgeGlow != null)
        {
            Color rc = rightEdgeGlow.color;
            float targetA = (currentShift > 0) ? 0.92f : 0f;
            rc.a = Mathf.MoveTowards(rc.a, targetA, dt * 7f);
            rightEdgeGlow.color = rc;
        }

        // Update active burst/spark/trail particles
        for (int i = activeParticles.Count - 1; i >= 0; i--)
        {
            var p = activeParticles[i];
            if (p.go == null)
            {
                activeParticles.RemoveAt(i);
                continue;
            }

            p.elapsed += dt;
            float t = Mathf.Clamp01(p.elapsed / p.duration);

            if (t >= 1f)
            {
                Destroy(p.go);
                activeParticles.RemoveAt(i);
                continue;
            }

            // Ease-out quad
            float ease = 1f - (1f - t) * (1f - t);
            if (!p.isTrail)
            {
                float sc = Mathf.Lerp(p.startScale, p.endScale, ease);
                p.go.transform.localScale = new Vector3(sc, sc, 1f);
                if (p.velocity.sqrMagnitude > 0.001f)
                {
                    p.go.transform.position += p.velocity * dt;
                    p.velocity *= Mathf.Exp(-6f * dt); // smooth drag
                }
            }

            Color c = p.baseColor;
            c.a = p.baseColor.a * (1f - ease);
            p.sr.color = c;
        }
    }

    private static Sprite GetSolidSprite()
    {
        if (cachedSolidSprite == null)
        {
            var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            cachedSolidSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        }
        return cachedSolidSprite;
    }

    private static Sprite GetRingSprite()
    {
        if (cachedRingSprite == null)
        {
            int size = 128;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float center = (size - 1) * 0.5f;
            float outerR = size * 0.46f;
            float thickness = 4.5f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - center;
                    float dy = y - center;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float dRing = Mathf.Abs(dist - outerR);
                    float alpha = Mathf.Clamp01(1f - (dRing / thickness));
                    alpha = alpha * alpha;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            tex.Apply();
            cachedRingSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }
        return cachedRingSprite;
    }

    private static Sprite GetGlowSprite()
    {
        if (cachedGlowSprite == null)
        {
            int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float center = (size - 1) * 0.5f;
            float maxR = size * 0.48f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - center;
                    float dy = y - center;
                    float t = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy) / maxR);
                    float alpha = (1f - t) * (1f - t);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            tex.Apply();
            cachedGlowSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }
        return cachedGlowSprite;
    }
}
