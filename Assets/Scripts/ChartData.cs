using System;
using System.Collections.Generic;

[Serializable]
public class NoteData
{
    public int lane;        // 0 ~ 3
    public double time;     // 노트 판정 시간 (초)
    public double duration; // 0이면 일반 단노트, > 0이면 롱노트 길이 (초)
}

[Serializable]
public class ChartData
{
    public string songTitle = "MySong";
    public float bpm = 120f;
    public float offset = 0f; // 첫 박자 시작 오프셋 (초)
    public List<NoteData> notes = new List<NoteData>();
}
