using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

public class RhythmSceneSetup : Editor
{
    [MenuItem("Tools/Rhythm Game/Setup 2D Scene")]
    public static void SetupScene()
    {
        // 1. 매니저 오브젝트 생성
        GameObject managers = new GameObject("--- Managers ---");
        CreateChild("GameManager", managers.transform);

        GameObject audioMgr = CreateChild("AudioManager", managers.transform);
        audioMgr.AddComponent<AudioSource>();

        CreateChild("NoteManager", managers.transform);

        // 2. 플레이 필드 (기어, 레인, 판정선) 생성
        GameObject playfield = new GameObject("--- Playfield ---");
        Sprite squareSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");

        // 기어 배경 (4키 기준 폭 4.4, 높이 10)
        GameObject bg = CreateSpriteObj("GearBackground", playfield.transform, squareSprite, new Color(0.1f, 0.1f, 0.12f, 0.9f), 0);
        bg.transform.position = new Vector3(0, 0, 0);
        bg.transform.localScale = new Vector3(4.4f, 10f, 1f);

        // 4개 레인 기준점 및 키빔 생성 (X좌표: -1.5, -0.5, 0.5, 1.5)
        GameObject lanesParent = CreateChild("Lanes", playfield.transform);
        GameObject beamsParent = CreateChild("KeyBeams", playfield.transform);

        float startX = -1.5f;
        for (int i = 0; i < 4; i++)
        {
            float xPos = startX + i * 1.0f;

            // 레인 기준점
            GameObject lane = CreateChild($"Lane_{i}", lanesParent.transform);
            lane.transform.position = new Vector3(xPos, 5f, 0); // 노트 스폰 높이(Y=5)

            // 키 입력 이펙트 (키빔)
            GameObject beam = CreateSpriteObj($"KeyBeam_{i}", beamsParent.transform, squareSprite, new Color(0.3f, 0.8f, 1f, 0.35f), 1);
            beam.transform.position = new Vector3(xPos, -1.5f, 0);
            beam.transform.localScale = new Vector3(0.95f, 4f, 1f);
            beam.SetActive(false); // 평소엔 꺼둠
        }

        // 판정선 (Y = -3.5)
        GameObject judgeLine = CreateSpriteObj("JudgeLine", playfield.transform, squareSprite, new Color(1f, 0.3f, 0.3f, 1f), 2);
        judgeLine.transform.position = new Vector3(0, -3.5f, 0);
        judgeLine.transform.localScale = new Vector3(4.4f, 0.12f, 1f);

        // 3. 기본 UI Canvas 생성
        GameObject canvasObj = new GameObject("UI_Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObj.AddComponent<GraphicRaycaster>();

        CreateUIText("ScoreText", canvasObj.transform, "SCORE: 0", new Vector2(0, 450), 36);
        CreateUIText("ComboText", canvasObj.transform, "0 COMBO", new Vector2(0, 150), 48);
        CreateUIText("JudgementText", canvasObj.transform, "PERFECT", new Vector2(0, -100), 40);

        // 4. 기본 노트 오브젝트 생성 (프리팹화 용도)
        GameObject note = CreateSpriteObj("Note_Sample", null, squareSprite, Color.cyan, 3);
        note.transform.position = new Vector3(-1.5f, 2f, 0);
        note.transform.localScale = new Vector3(0.95f, 0.25f, 1f);

        Debug.Log("2D 리듬게임 기본 씬 오브젝트 생성이 완료되었습니다!");
    }

    private static GameObject CreateChild(string name, Transform parent)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent);
        return obj;
    }

    private static GameObject CreateSpriteObj(string name, Transform parent, Sprite sprite, Color color, int sortingOrder)
    {
        GameObject obj = new GameObject(name);
        if (parent != null) obj.transform.SetParent(parent);
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = sortingOrder;
        return obj;
    }

    private static void CreateUIText(string name, Transform parent, string defaultText, Vector2 anchoredPos, int fontSize)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        Text txt = obj.AddComponent<Text>();
        txt.text = defaultText;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = fontSize;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = Color.white;

        RectTransform rt = txt.GetComponent<RectTransform>();
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = new Vector2(400, 100);
    }
}