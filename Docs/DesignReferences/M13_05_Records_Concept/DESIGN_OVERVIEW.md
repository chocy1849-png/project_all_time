# M13-05 — Records 디자인 콘셉트 (Direction B)

버전: 2026-11-18 / Draft 01  
프로젝트: 《우리가 만났던 모든 시대》  
대상: Records (Timeline / Gallery / Archive / Achievements)

## 목적과 공통 방향

- M13-03 Settings 및 M13-04 Save/Load와 동일한 **차콜·청록·골드** 기반의 낮은 채도, 매트한 질감, Pretendard 계열 타이포그래피.
- 메뉴별 목적을 다르게 드러내는 정보 설계. *하나의 반복 카드 레이아웃을 네 화면에 재사용하지 않음*.
- 키보드 포커스(골드)와 선택/활성(청록)을 분리하고, Lock은 실제 콘텐츠를 공개하지 않는 시각적 가림으로 표현.
- 1600×900을 디자인 기본 좌표계로 삼고, 1280×720과 1920×1080은 동일 비율의 반응형 목업 캡처로 제시.

## 화면 설계

| 화면 | 기본 구성 | 의도 |
|---|---|---|
| Timeline | 챕터 인덱스(좌) + 세로 사건 연속선(중) + 장면 상세·Replay(우) | 진행 경로를 한눈에 파악하고 완료된 장면만 다시 보기 |
| Gallery | 3열×2행 CG 그리드 + 해금 필터 + 뷰어 | 작은 메뉴 없이 CG 이미지에 시각적 집중; 미해금 제목·이미지 보호 |
| Archive | 분류(좌) + 항목 목록(중) + 긴 본문(우) | 문서 읽기와 탐색을 동시에 지원 |
| Achievements | 달성 현황 + 2열 수집 카드 + 큰 배지 상세 | 획득/미획득 대비, 숨김 업적의 정체성 보호 |

## 상태 미리보기

웹 시안 상단의 `예시 상태 · 일부 해금` 버튼으로 *디자인 시연용* 해금 상태를 전환한다.

- 탭 전환, Timeline 항목 선택 및 Replay 확인 예시.
- Gallery 전체·해금·미해금 필터, 미리보기 확장, 잠긴 카드 클릭.
- Archive 분류/항목 선택, 잠긴 문서 상세.
- Achievements 선택 및 상세 패널.
- `Esc`로 임시 팝업 닫기, `Alt+←/→`로 탭 이동(웹 데모 한정).

위 인터랙션은 사용자 화면 검토를 위한 **HTML 목업**이며 Unity 기능이 연결되어 있지 않다. 기존 Replay 권한, CG Gallery 해금·뷰어, Archive 본문, 업적 서비스의 권한이 실제 구현의 기준이다. `Alt+←/→` 등 웹 데모 키를 새 게임 단축키로 요구하지 않는다.

## 프로젝트 소스에서 확인한 실제 카탈로그

- Timeline: `1부 — 깨우는 사람`과 장면 8개.
- Gallery: `닳은 아이 신발`, `바닷가의 준호`, `바다 사진`, `돌아온 가방`, `새 신발`, `식탁의 순간` 총 6개.
- Archive 분류: `인물`, `진료와 회차`. 실제 항목으로 `로프`, `각성고갈증`, `시대 몰입`, `동행자`, `정상 종료 확인` 등이 존재.
- Achievements: `첫 장면`, `기억의 한 장`, `기록 모으기`, `기억의 장면들` 총 4개.

**해금 숫자·순서·상태는 연출용 예시 데이터로 실제 사용자 진행률이 아니다.** 카탈로그 정식 제목은 해금된 경우에만 표시해야 한다. Timeline의 장면 Replay는 실제 `CanReplay` 판단을 따라야 하며, Locked/Available/InProgress/Completed 등 세부 투영 상태를 단순한 웹 데모 상태로 치환하지 않아야 한다.

## 주요 색상

| 역할 | 예시 HEX |
|---|---|
| Modal base | `#292F32` |
| Secondary surface | `#30383B` |
| Nested panel | `#242F33` |
| Card | `#293538` |
| Text | `#EDEAE3` |
| Secondary text | `#B7C2BD` |
| Muted | `#8B9E9C` |
| Active teal | `#83B7AD` |
| Selected teal surface | `#355855` |
| Keyboard focus gold | `#D7B88A` |
| Warning | `#D38C87` |

UI 표시는 브라우저의 폰트 대체에 따라 실제 Unity Pretendard 렌더링과 다소 다를 수 있다. 프로젝트에는 Pretendard v1.3.9가 이미 도입되어 있으므로 기존 라이선스 및 TMP 에셋 재사용을 전제로 한다. 새로운 테마 시스템은 필요하지 않다.

## 시안 이미지의 출처와 이용 범위

- `assets/background_kitchen.jpg`, `gallery_table_preview.jpg`: **사용자 첨부 M13_04.zip 안의 게임플레이 캡처**에서 UI 레이아웃 확인 목적으로 추출·재구성.
- `assets/gallery_sea_study.svg`, `gallery_shoe_study.svg`: 이 콘셉트 패키지용으로 제작한 **임시 벡터 스터디**. 실제 프로젝트 CG 아트가 아니며 대체 대상.
- 나머지 Lock/업적 배지는 HTML/CSS 기반 시각 목업. 실제 업적 배지 이미지와 해금 정보는 각 서비스/카탈로그 기준.
- 기존 게임의 CG·Archive 본문·Achievements 해금률은 브라우저 목업에 주입하지 않음. 화면 내 일부 설명 문구는 배치 확인용 텍스트.

## 파일 목록

- `M13_05_Records_Concept.html`: HTML/CSS/JS 원본, 탭·상태·뷰어 시연.
- `M13_05_Timeline_720/900/1080.png`: 타임라인 3해상도.
- `M13_05_Gallery_720/900/1080.png`: 갤러리 3해상도.
- `M13_05_Archive_720/900/1080.png`: 아카이브 3해상도.
- `M13_05_Achievements_720/900/1080.png`: 업적 3해상도.
- `M13_05_Gallery_Viewer_900.png`: 확장 감상.
- `M13_05_Gallery_Locked_900.png`: 잠긴 그림 안내.
- `M13_05_Timeline_Locked_900.png`: 잠긴 장면.
- `M13_05_Archive_Locked_900.png`: 잠긴 문서.
- `M13_05_Archive_People_900.png`: 인물 분류.
- `M13_05_Achievement_Locked_900.png`: 숨김 업적.
- `M13_05_Contact_Sheet.jpg`: 주요 화면 일괄 미리보기.

모든 PNG는 HTML 목업을 브라우저 엔진으로 렌더링한 **디자인 시안**이지 Unity Game View 캡처가 아니다.

## 시안 검토 쟁점

1. 상단 4개 탭을 유지할지, Settings처럼 좌측 고정 내비게이션으로 바꿀지. 현재는 콘텐츠 영역 활용을 위해 상단 탭을 추천.
2. Gallery에서 미해금 카드의 위치를 유지할지 실제 잠금 정책에 따라 숨길지. 현재는 레이아웃 예시로 슬롯을 남겼으나, 실제 서비스의 spoiler-safe projection이 우선.
3. Timeline의 우측 장면 상세 레이아웃을 유지하되, Replay 불가 장면의 설명은 명확히 한다.
4. Archive 장문 가독성과 스크롤 영역 분리, Achievements 카드 높이 및 배지 제작은 이후 Unity 화면에서 검증.
