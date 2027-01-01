# 🎯 stm32-duck-hunt-game

**한국어** | [English](./README_en.md)

***Unity 기반 레트로 오리 사냥 게임***

![game-0.png](./Docs/media/game-0.png)

![game-1.png](./Docs/media/game-1.png)

![game-2.gif](./Docs/media/game-2.gif)

풀숲에서 날아오르는 오리를 사격하는 **2D 슈팅 게임**입니다. 마우스로 플레이하거나, **STM32 보드에 연결한 컨트롤러**로 화면을 조준하여 플레이할 수 있습니다.


## 🎮 프로젝트 소개

- 오리 한 마리마다 **세 발**을 사격할 수 있습니다. 오리를 명중시킬 때마다 다음 오리의 속도가 증가하고, 세 발이 모두 빗나가면 게임이 끝납니다

- 적은 발수로 명중시킬수록 높은 점수를 획득하고, **첫 발 명중을 연속으로 달성하면** 보너스 점수를 추가로 획득합니다


## 📏 게임 규칙

- 오리의 속도는 8에서 시작하며, 오리를 명중시킬 때마다 2씩 증가합니다

- 명중 점수는 `(100 + 속도 x 10) x 배수 + 연속 보너스`로 계산합니다

| 명중한 발 | 배수 |
| --- | --- |
| **첫 번째** | 3 |
| **두 번째** | 2 |
| **세 번째** | 1 |

- 연속 보너스는 첫 발 명중을 연속으로 달성한 두 번째 오리부터 100점, 200점과 같이 100점씩 증가하고, 한 발이라도 빗나가면 초기화됩니다


## ✨ 구현 결과

- **개와 오리의 연출**

  게임을 시작하면 개가 등장하여 냄새를 맡고 풀숲으로 뛰어든 뒤, 오리가 날아오릅니다. 오리를 명중시키면 개가 오리를 들고 나타나고, 세 발이 모두 빗나가면 오리가 날아간 뒤 개가 웃습니다

- **속도에 따른 난이도 상승**

  오리는 이동 범위의 경계에서 반사되고, 비행 중에 무작위로 방향을 전환합니다. 속도가 증가할수록 방향을 더 자주 전환합니다

- **마우스와 컨트롤러 입력**

  두 입력 모두 사격하면 화면을 약 120 ms 동안 암전하고 오리의 위치에 흰색 히트 박스를 표시합니다. 마우스는 클릭한 위치로, 컨트롤러는 조도 센서가 측정한 밝기 차이로 명중을 판정합니다

- **시리얼 설정 화면**

  보드를 연결한 포트와 보드 레이트, 명중 판정에 사용하는 밝기 임계값을 게임 안에서 변경할 수 있습니다


## 🧑‍💻 담당 작업 상세

### 게임 진행과 명중 판정

- **목표**

  사격, 명중 판정, 연출이 서로 겹치지 않고 정해진 순서로 실행되도록 게임의 상태를 관리합니다

- **구현 내용**

  `GameManager`는 게임의 상태를 `idle`, `wait`, `playing`, `over`로 구분하고, `playing` 상태에서만 사격 입력을 처리합니다. 사격 입력이 발생하면 상태를 `wait`로 전환하고 판정과 연출을 코루틴으로 순서대로 실행한 뒤 다시 `playing`으로 전환하므로, 연출이 끝나기 전에는 다음 사격을 처리하지 않습니다

  마우스 입력은 `clickHitTest()`가 처리합니다. 화면을 암전하고 120 ms 뒤에 클릭한 위치로 레이를 발사하여 히트 박스와 교차하는지 검사합니다. 컨트롤러 입력은 `serialHitTest()`가 처리하며, 보드의 측정값을 수신할 때까지 대기한 뒤 트리거 값과의 차이를 임계값과 비교합니다. 암전된 동안에는 오리가 정지하므로 사격한 순간의 위치를 기준으로 판정합니다

- **관련 코드**

  [`Assets/Scripts/GameManager.cs`](./Assets/Scripts/GameManager.cs), [`Assets/Scripts/ScoreTextController.cs`](./Assets/Scripts/ScoreTextController.cs)


### 오리와 개의 움직임

- **목표**

  오리가 화면 안에서 예측하기 어려운 경로로 비행하고, 명중시킬수록 난이도가 상승하게 합니다

- **구현 내용**

  `DuckController.fly()`는 카메라가 비추는 영역과 오리의 크기로 좌우와 위쪽 경계를 계산하고, 아래쪽 경계는 풀숲 높이의 고정된 값을 사용합니다. 오리가 경계에 도달하면 이동 방향을 반전합니다. 비행을 시작하거나 방향을 무작위로 전환한 뒤 1초가 지나면 프레임마다 낮은 확률로 새 방향을 선택하며, 이 확률은 오리의 속도가 빠를수록 증가합니다. 이동 방향의 기울기에 따라 수평 비행과 상승 비행 애니메이션을 전환하여 재생합니다

  `DogController`는 오리를 찾는 장면, 오리를 들어 올리는 장면, 웃는 장면을 각각 코루틴으로 구현합니다. 장면마다 정렬 레이어를 변경하여, 걷는 동안에는 개를 풀숲 앞에, 뛰어든 뒤에는 풀숲 뒤에 표시합니다

- **관련 코드**

  [`Assets/Scripts/DogController.cs`](./Assets/Scripts/DogController.cs), [`Assets/Scripts/DuckController.cs`](./Assets/Scripts/DuckController.cs)


### 시리얼 통신과 설정

- **목표**

  보드가 전송한 밝기 값을 명중 판정에 전달하고, 코드를 수정하지 않고 포트와 임계값을 변경하며, 같은 코드로 Windows와 macOS를 모두 빌드합니다

- **구현 내용**

  `SerialManagerWin64`는 시리얼 포트를 열고 별도 스레드에서 메시지를 한 줄씩 수신하여 큐에 추가합니다. Unity API는 메인 스레드에서만 호출할 수 있으므로, `Update()`가 큐에서 메시지를 꺼내 해석하고 밝기 값을 `SerialIPC`에 전달합니다. `SerialIPC`는 트리거 값과 측정값의 수신 여부를 각각 저장합니다. 새 트리거 값을 수신하면 남아 있던 측정값을 폐기하여, 다음 사격을 이전 값으로 판정하지 않게 합니다. 점수와 남은 탄 수는 코루틴이 0.5초마다 보드로 전송합니다

  `UIManager`는 설정 화면을 열 때마다 포트 목록을 갱신하고, `APPLY`를 누르면 선택한 값을 `GameConfig`에 저장합니다. 포트는 `START`를 누를 때 엽니다. 포트를 열지 못하면 경고만 기록하고 게임을 시작하므로, 컨트롤러가 없는 환경에서는 마우스로 플레이할 수 있습니다

  macOS 빌드는 시리얼 통신을 지원하지 않습니다. 플랫폼마다 코드를 수정하지 않도록, 전처리 지시문으로 macOS에서만 연결을 건너뜁니다. 시리얼 포트가 연결된 상태에서는 마지막 사격의 밝기 차이를, 연결되지 않은 상태에서는 점수를 화면에 표시합니다

- **관련 코드**

  [`Assets/Scripts/GameConfig.cs`](./Assets/Scripts/GameConfig.cs), [`Assets/Scripts/SerialIPC.cs`](./Assets/Scripts/SerialIPC.cs), [`Assets/Scripts/SerialManagerWin64.cs`](./Assets/Scripts/SerialManagerWin64.cs), [`Assets/Scripts/UIManager.cs`](./Assets/Scripts/UIManager.cs)


## 🛠️ 기술 스택

- **Language**: C#

- **Engine**: Unity 6.7 LTS(Universal Render Pipeline 2D)

- **Libraries**: Input System, System.IO.Ports, TextMesh Pro


## 🖥️ 구조

```mermaid
flowchart LR
    Mouse[마우스] --> Manager[GameManager]
    Board[STM32 보드] <-->|시리얼| Serial[SerialManagerWin64]
    Serial -->|밝기 값| IPC[SerialIPC]
    IPC --> Manager
    Manager -->|점수, 남은 탄 수| Serial
    UI[UIManager] -->|게임 시작| Manager
    UI -->|포트 열기| Serial
    UI -->|설정 저장| Config[GameConfig]
    Config -->|포트, 보드 레이트| Serial
    Config -->|임계값| Manager
    Manager --> Duck[DuckController]
    Manager --> Dog[DogController]
    Manager --> Score[ScoreTextController]
```

- 동작 흐름

    1. `START`를 누르면 `UIManager`가 시리얼 포트를 열고 게임을 시작합니다

    2. `GameManager`가 개의 등장 연출을 실행한 뒤 오리를 출현시키고 사격 입력을 처리합니다

    3. 사격 입력이 발생하면 화면을 암전하고 히트 박스를 표시한 뒤 명중을 판정합니다

    4. 명중하면 점수를 추가하고, 연출이 끝난 뒤 더 빠른 오리를 출현시킵니다

    5. 세 발이 모두 빗나가면 게임을 끝내고, 화면을 클릭하면 타이틀 화면으로 이동합니다


## 📁 디렉토리 구조

```
game/
├── Assets/
│   ├── Animations/     // 개와 오리의 애니메이션
│   ├── Arts/           // 로고와 스프라이트
│   ├── Audios/         // 배경 음악과 효과음
│   ├── Fonts/          // 게임 폰트
│   ├── Plugins/        // System.IO.Ports
│   ├── Prefabs/        // 버튼과 점수 표시
│   ├── Scenes/         // 게임 씬
│   ├── Scripts/        // 게임 코드
│   ├── Settings/       // Universal Render Pipeline 설정
│   └── TextMesh Pro/   // TextMesh Pro 기본 자료
├── Docs/
│   └── media/          // README 미디어
├── Packages/           // Unity 패키지 목록
├── ProjectSettings/    // Unity 프로젝트 설정
└── ThirdParty/         // 라이브러리의 라이선스 원문
```


## ❓ 빌드 및 실행

### 릴리즈 실행

1. `stm32-duck-hunt.exe` 실행

- 실행 환경

    - Windows 10(21H1 이상) / 11(x64)


### 소스 빌드

- 요구 사항

    - Unity 6.7 LTS(6000.7.1f1)

    - 빌드할 플랫폼의 Unity 빌드 모듈(Windows / macOS)

1. Unity Hub에서 `game` 폴더 열기

2. `File > Build Profiles`에서 빌드할 플랫폼 선택

3. `Build`를 눌러 빌드 후 실행

- 참고

    - `System.IO.Ports`를 사용하려면 `Api Compatibility Level`이 `.NET Framework`여야 합니다

    - macOS 빌드는 시리얼 통신을 지원하지 않아 마우스로만 플레이할 수 있습니다


## 🕹️ 조작 방법

| 입력 | 동작 |
| --- | --- |
| **마우스 왼쪽 버튼** | 사격, 게임이 끝난 뒤에는 타이틀 화면으로 이동 |
| **컨트롤러 트리거** | 사격 |
| **Esc** | 게임 종료 |


## 🔌 시리얼 설정

컨트롤러로 플레이할 때만 필요합니다. 타이틀 화면의 `SERIAL SETTINGS`에서 값을 변경하고 `APPLY`를 누릅니다.

| 항목 | 기본값 | 설명 |
| --- | --- | --- |
| **SERIAL PORT** | - | 보드를 연결한 포트 |
| **Baud Rate** | 115200 | 펌웨어와 같은 값이므로 변경하지 않아도 됩니다 |
| **Threshold** | -20 | 명중 판정에 사용하는 밝기 차이의 기준. 값이 낮을수록 명중으로 판정되기 쉽습니다 |

- 컨트롤러로 사격할 때마다 화면에 밝기 차이를 표시합니다. 오리를 조준했을 때와 빗나갔을 때의 값 사이로 `Threshold`를 설정합니다

- 컨트롤러로 플레이하는 동안 점수와 남은 탄 수는 모바일 앱에서 확인할 수 있습니다

- 포트를 고르고 `APPLY`를 누른 뒤 `START`를 누르면 연결됩니다


## 📄 서드파티 라이브러리

| 이름 | 저작자 | 버전 | 라이선스 |
| --- | --- | --- | --- |
| **[System.IO.Ports](https://www.nuget.org/packages/System.IO.Ports)** | .NET Foundation and Contributors | 10.0.1 | [MIT License](./ThirdParty/System.IO.Ports/LICENSE.TXT) |
| **[TextMesh Pro](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/TextMeshPro/index.html)** | Unity Technologies | - | [Unity Companion License](https://unity.com/legal/licenses/unity-companion-license) |


## 🎨 서드파티 에셋

| 이름 | 저작자 | 라이선스 |
| --- | --- | --- |
| **[Barn Job](https://freesound.org/people/ADnova/sounds/361342/)** | ADnova | [Creative Commons Zero v1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) |
| **[bell ding 2.wav](https://freesound.org/people/5ro4/sounds/611112/)** | 5ro4 | [Creative Commons Zero v1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) |
| **[BigBlueTerm437 Nerd Font Mono](https://github.com/ryanoasis/nerd-fonts)** | Nerd Fonts, VileR([원작](https://int10h.org/blog/2015/12/bigblue-terminal-oldschool-fixed-width-font/)) | [Creative Commons Attribution Share Alike 4.0 International](./Assets/Fonts/BigBlueTerminal/LICENSE.TXT) |
| **[Chuckles_man_grinning_sqeeek.wav](https://freesound.org/people/sqeeeek/sounds/380101/)** | sqeeeek | [Creative Commons Zero v1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) |
| **[Dog_Bark.wav](https://freesound.org/people/michael_grinnell/sounds/464400/)** | michael_grinnell | [Creative Commons Zero v1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) |
| **[Duck Hunt Remastered 스프라이트](https://github.com/Daniel-The-Fox/duck-hunt-remastered)** | Daniel The Fox, Pik([원작](https://www.spriters-resource.com/custom_edited/duckhuntcustoms/asset/63915/)) | [The Spriters Resource 스프라이트 라이선스](https://www.spriters-resource.com/page/tou/) |
| **[Ducks](https://freesound.org/people/D4XX/sounds/607226/)** | D4XX | [Creative Commons Zero v1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) |
| **[Flapping Foley](https://freesound.org/people/bbrocer/sounds/381954/)** | bbrocer | [Creative Commons Zero v1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) |
| **[Liberation Sans](https://github.com/liberationfonts/liberation-fonts)** | Google Corporation, Red Hat, Inc. | [SIL Open Font License 1.1](./Assets/TextMesh%20Pro/Fonts/LiberationSans%20-%20OFL.txt) |
| **[Screaming Duck](https://freesound.org/people/D4XX/sounds/607225/)** | D4XX | [Creative Commons Zero v1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) |
| **[Shotgun Shot 03.wav](https://freesound.org/people/LilMati/sounds/473846/)** | LilMati | [Creative Commons Zero v1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) |

- 스프라이트와 사운드는 Daniel The Fox가 [Duck Hunt Remastered](https://github.com/Daniel-The-Fox/duck-hunt-remastered)에 맞게 고쳐 사용합니다


## 📚 참고 자료

- Nintendo, [Duck Hunt](https://www.nintendo.com/jp/famicom/software/hvc-dh/index.html), 1984

- Daniel The Fox, [Duck Hunt Remastered](https://danielthefox.itch.io/duck-hunt-remastered)


## ⚖️ 라이선스

이 디렉토리의 코드와 자료는 MIT 라이선스로 공개합니다. 서드파티 라이브러리와 에셋은 위 표에 적은 각 권리자의 조건을 따릅니다. 자세한 내용은 [LICENSE](../LICENSE)를 확인해 주세요.
