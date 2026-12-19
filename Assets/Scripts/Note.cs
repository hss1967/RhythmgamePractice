using UnityEngine;

public class Note : MonoBehaviour
{
    public int laneIndex;
    public double targetTime;

    private float judgeLineY;
    private float noteSpeed;

    public void Init(int lane, double time, float judgeY, float speed)
    {
        laneIndex = lane;
        targetTime = time;
        judgeLineY = judgeY;
        noteSpeed = speed;
        UpdatePosition();
    }

    private void Update()
    {
        UpdatePosition();
    }

    private void UpdatePosition()
    {
        if (AudioManager.Instance == null || !AudioManager.Instance.IsPlaying) return;

        // 남은 시간 * 배속만큼 판정선 위에 배치
        double timeDiff = targetTime - AudioManager.Instance.SongTime;
        Vector3 pos = transform.position;
        pos.y = judgeLineY + (float)(timeDiff * noteSpeed);
        transform.position = pos;
    }
}