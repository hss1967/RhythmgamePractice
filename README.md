# RhythmgamePractice (연습용리듬게임)

Unity와 FMOD Studio를 활용해 제작한 **4+2 시프트 기어 방식**의 2D 리듬게임 연습 프로젝트입니다.

## 주요 기능
- **4+2 시프트 기어 시스템**: 기본 중앙 4레인(`D F J K`)을 기준으로, 좌·우 시프트 키를 누르고 있는 동안 4라인 기어가 좌/우 추가 레인(빨강/파랑)으로 부드럽게 이동하고 떼면 중앙으로 복귀
- **단노트 & 롱노트 지원**: JSON 기반 채보(`Assets/StreamingAssets/Charts/<곡명>/<난이도>.json`)로 단노트, 동시치기, 롱노트(홀드 틱 점수·콤보) 처리
- **FMOD 오디오 동기화**: FMOD 타임라인(`getTimelinePosition`) 기반 노트 낙하 및 판정(`PERFECT / GREAT / GOOD / MISS`)
- **미니멀 다크 프로 UI**: 곡 선택 → 난이도 선택 메뉴([MenuScene.unity](Assets/Scenes/MenuScene.unity)) 및 기어 밀착형 인게임 HUD([PlayScene.unity](Assets/Scenes/PlayScene.unity))
- **타격감 이펙트**: 레인별 히트 링 & 스파크, 롱노트 홀드 글로우, 시프트 엣지 글로우 & 슬라이드 잔상, 콤보/판정 펀치, 키빔 페이드아웃

## 조작법
| 기능 | 키 |
| :--- | :--- |
| 노트 입력 (4키) | `D`, `F`, `J`, `K` |
| 기어 왼쪽 이동 (홀드) | `Left Shift` / `S` / `←` |
| 기어 오른쪽 이동 (홀드) | `Right Shift` / `L` / `→` |
| 메뉴로 돌아가기 | `ESC` |

## 프로젝트 구조
- `Assets/Scenes/` — `MenuScene.unity` (메인/곡 선택), `PlayScene.unity` (인게임), `ChartEditorScene.unity` (채보 에디터)
- `Assets/Scripts/` — `MenuManager.cs`, `NoteManager.cs`, `Note.cs`, `AudioManager.cs`, `RhythmEffects.cs`, `ChartData.cs`, `GameSession.cs`
- `Assets/Sprite/` — 미니멀 다크 프로 기어 및 4종 노트 스프라이트 (`Gear`, `BNote`, `YNote`, `RNote`, `SideBNote`)
- `Assets/StreamingAssets/Charts/` — 곡별 JSON 채보 파일
