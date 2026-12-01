# M13-06 — Backlog 디자인 콘셉트 / Direction B

Draft 01 · 2026-11-30 · 《우리가 만났던 모든 시대》

이 패키지는 디자인 검토용 HTML/CSS/JS와 브라우저 PNG 시안이다. Codex 구현 지시서나 Unity 검증 결과가 아니다. M13-05 Records 작업과 독립적으로 준비했다. 프로젝트 파일·사용자 저장 데이터는 변경하지 않았다.

## 1. 비교 및 설계 의도

- 기존 프로젝트 Backlog (사용자 첨부 `스크린샷 2026-11-17 160326.png`): 이름과 대사가 위아래로 놓인 작은 중앙 모달, 넓은 빈 공간, 흰색 기본 닫기 버튼. 기존 세션 읽기 전용 기능 자체는 유지한다.
- 사니양 연구실 Backlog (사용자 첨부 `스크린샷 2026-11-10 165403.png`): 넓은 가로형 개별 대화 행, 화자/본문 영역 분리, 우측 스크롤바와 닫기. 큰 아이콘 및 높은 카드 높이는 단문에서 공간을 많이 소모하므로 그대로 복제하지 않는다. 스크린샷만으로 개별 아이콘의 동작은 확정하지 않는다.
- M13-03 Settings, M13-04 Save/Load, M13-05 Records 디자인팩: 동일한 차콜 매트 패널, 청록 강조, 골드 포커스, Pretendard 계열 타이포그래피. Backlog의 목적은 재독이므로 카드 그리드나 사이드바 대신 단일 읽기 영역을 사용한다.
- Ren'Py 공식 Dialogue History: 표시된 대화/내레이션을 기록하는 방식. 음성 재생 및 rollback은 별도 데이터와 실행 조건이 필요한 기능이므로 현재 프로젝트에 있다고 가정하지 않는다.

## 2. 화면 구성

1600×900 기본 디자인 좌표. 외곽 모달 1444×823, 좌우 78px, 상단 38px. 밝고 어두운 배경을 dim 처리하고 텍스트가 놓이는 표면은 불투명하게 유지한다. 720/1080 PNG는 해당 실제 브라우저 뷰포트에서 16:9 시안을 비례 렌더링한 결과다.

| 영역 | 디자인 |
|---|---|
| 헤더 | ALL TIME / INTERFACE SYSTEM, 대화 기록, 한 줄 설명, 우측 X 닫기 |
| 목록 머리글 | 화자 / 대화 내용 / 현재 세션 실제 기록 개수의 자리 |
| 대화 행 | 화자 열 174px, 간격 24px, 나머지 본문. 단문 기준 최소 약 78px, 긴 문장은 자동 높이 확장 |
| 내레이션 | 화자명 없는 기록에 중립적인 '내레이션' 유형 표시; 실제 화자명을 만들어 넣지 않음 |
| 최신 기록 | 청록 표면과 왼쪽 얇은 강조, '가장 최근 대화' 표시. 선택 가능하거나 되돌릴 수 있다는 의미가 아님 |
| 스크롤 | 36px 입력 레인, 8px 레일, 16px 보이는 손잡이, 최소 손잡이 높이 48px. 패널 오른쪽 및 본문과 독립된 간격. 기록이 짧으면 레인 숨김, 공간은 유지 |
| 푸터 | 현재 탐색 위치(처음/이전/최신), 처음으로·최신으로·게임으로 돌아가기. 처음/최신 버튼은 각각 도달 시 비활성 |

상단 '시안 상태' 셀렉터 및 하단 시안 안내 문구는 **웹 데모용**이며 운영 UI의 기능이 아니다. 본문은 말줄임 없이 줄바꿈하며 한글/영어 혼합 장문을 수용한다. 모든 대화 행은 읽기 전용이다. 검색·화자 필터·음성 재생·초상화·장면 점프·시간표시는 기본 범위에 넣지 않았다. 처음/최신 이동 및 기록 개수는 기존 데이터로 계산할 수 있는 제안된 표시/탐색 기능이다.

## 3. 실제 데이터 범위와 디자인 구분

2026-11-30 조회한 GitHub main 트리의 다음 소스를 확인했다.
- `Assets/_Project/Scripts/Dialogue/VNBacklogEntry.cs`: LineId, SpeakerName, Text, IsNarration (화자명이 비어 있을 때).
- `VNBacklogService.cs`: 현재 애플리케이션 세션의 순서 있는 기록, Count, EntryAdded, ClearSession.
- `VNBacklogItem.cs`: 화자명 및 대사 표시, 내레이션에서는 화자 컨테이너 비표시.
- `VNBacklogModal.cs`: 읽기 전용 pooled CanvasGroup, 기존 ScrollRect, 열 때 전체 기록 바인딩 후 최신으로 이동, CloseRequested 이벤트.

목업의 마지막 세 줄은 사용자가 올린 기존 Backlog 스크린샷의 대사다. 나머지 대사와 장문은 레이아웃 확인용 예시이며 정식 시나리오가 아니다. 12개/13개/3개는 시안 데이터 개수다. 같은 LineId가 여러 번 등장할 수 있는 실제 발생 기록을 임의로 합치거나 제거하지 않는 방향이다. 내레이션 유형 표기는 새 화자 데이터가 아니다. 로그의 순서나 세션 수명, 저장/복원 동작을 바꾸는 콘셉트가 아니다.

## 4. 디자인 토큰

| 토큰 | HEX |
|---|---|
| 모달 | #292F32 |
| 목록 배경 | #222D30 |
| 헤더 행 | #263337 |
| 본문 | #EDEAE3 |
| 보조 본문 | #C4CFCA |
| 보조 텍스트 | #B7C2BD |
| 화자/키보드 포커스 | #D7B88A |
| 최신 기록 표면 | #304744 |
| 강조/손잡이 | #83B7AD |
| 레일 | #405652 |

1600 기준 대사 23px, 화자 20px, 제목 34px. 본문 line-height 1.65. Pretendard Regular/Medium/SemiBold를 디자인 기준으로 하고, 브라우저에서는 설치 상태에 따라 Noto Sans CJK KR 등 대체 글꼴을 사용한다. 폰트 파일은 패키지에 포함하지 않았다. 실제 Unity TMP 글리프/아틀라스 및 대비 검증은 후속 작업에서 별도 필요하다.

## 5. HTML 조작과 PNG

HTML 파일은 배경 이미지가 내장된 독립 파일이다. 브라우저로 열면 긴 기록/짧은 기록/긴 문장/빈 기록/어두운 배경을 바꿀 수 있다. 휠, 손잡이 드래그, 스크롤 영역 PageUp/PageDown, 처음/최신 버튼, Esc 및 닫기/다시 열기가 동작한다. 웹 키 입력은 시연일 뿐 실제 게임 단축키 신설을 의미하지 않는다.

- `M13_06_Backlog_Latest_720/900/1080.png`: 기본 최신 위치 3개 해상도
- `M13_06_Backlog_Top_900.png`: 첫 기록 위치
- `M13_06_Backlog_Short_900.png`: 세 줄, 스크롤 없음
- `M13_06_Backlog_Long_720/900.png`: 한영 혼합 장문
- `M13_06_Backlog_Empty_720/900.png`: 빈 상태
- `M13_06_Backlog_Dark_900.png`: 어두운 배경
- `M13_06_Contact_Sheet.jpg`: 4개 상태 한 장 비교
- `RENDER_CHECK.json`: 실제 브라우저 레이아웃/조작 검사 요약

배경 주방 이미지는 이전 M13-05 패키지에서 사용한 사용자의 M13-04 게임플레이 캡처 기반 재구성 이미지다. 어두운 배경은 사용자 첨부 M13_04.zip의 `gameplay_storage_before_900.png` 상단 크롭을 시안용으로 사용했다. 프로젝트의 원본 배경 자산으로 간주하지 않는다.

## 6. 참고 자료

- Ren'Py Dialogue History: https://renpy.org/doc/html/history.html
- Microsoft XAG 102 (Contrast): https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/102
- Microsoft XAG 112 (UI navigation): https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/112
- Microsoft XAG 113 (UI focus handling): https://learn.microsoft.com/en-us/xbox/accessibility/xbox-accessibility-guidelines/113
- Unity uGUI ScrollRect: https://github.com/Unity-Technologies/uGUI/blob/main/com.unity.ugui/Documentation~/script-ScrollRect.md

웹 자료는 읽기, 대비, 스크롤, 포커스 원칙을 참고하는 용도다. 현재 프로젝트의 기능 존재 여부는 GitHub 소스 확인이 기준이다.
