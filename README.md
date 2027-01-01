# 🦆 stm32-duck-hunt

**한국어** | [English](./README_en.md)

***부산대학교 정보컴퓨터공학부 임베디드시스템설계및실험(2025-2): 센서 기반 레트로 오리 사냥 게임***

2025.10. ~ 2025.12.

1팀: 장민준([@nacho2407](https://github.com/nacho2407)), 김한솔([@Dungsoljoly](https://github.com/Dungsoljoly)), 정유진([@yujinee213](https://github.com/yujinee213)), 송승우([@hardjava](https://github.com/hardjava))

총 모양 컨트롤러로 모니터 속 오리를 사격하는 레트로 슈팅 게임입니다. **STM32 보드**가 조도 센서로 측정한 화면의 밝기를 전송하면 **Unity 게임**이 명중을 판정하고, **Android 앱**이 블루투스로 수신한 점수와 남은 탄 수를 표시합니다.


## 🎮 프로젝트 소개

- **학부 임베디드시스템설계및실험 강의의 텀 프로젝트**로 제작한 게임입니다. MCU 기반 개발 보드, PC 게임, 모바일 앱을 하나의 시스템으로 연동하여, 센서 데이터 수집부터 실시간 처리, 통신 중계, 게임 로직 반영까지 이어지는 End-to-end 아키텍처를 구현했습니다

- 과거 컴퓨팅 자원이 한정적이던 시절, 현대 MCU 수준의 가벼운 하드웨어 장비를 창의적으로 활용하여 **광전자식 HIT 판정**을 구현한 게임 개발 사례(Nintendo의 Duck Hunt, 1984)에 영감을 받았습니다

- 사격하는 순간 화면을 암전하고 목표만 밝게 표시한 뒤, **조도 센서가 측정한 밝기 차이로 명중을 판정**합니다


## 📸 미리보기

![0.jpg](./docs/media/0.jpg)

![1.jpg](./docs/media/1.jpg)

![2.gif](./docs/media/2.gif)

![game-2.gif](./game/Docs/media/game-2.gif)


## ✨ 구현 결과

- **조도 센서 기반 명중 판정**

  트리거를 누르면 게임이 약 120 ms 동안 화면을 암전하고 오리의 위치에 흰색 히트 박스만 표시합니다. 보드가 이 구간의 밝기를 측정하고, 게임이 트리거를 누른 순간의 밝기와 비교하여 명중을 판정합니다

- **컨트롤러 제작**

  총 모양의 틀에 조도 센서, 트리거로 사용하는 터치 센서, 진동 모터를 장착했습니다. 사격할 때마다 진동 모터가 짧게 동작합니다

- **보드를 경유하는 게임과 앱의 연동**

  보드가 컨트롤러의 입력을 시리얼 통신으로 게임에 전송하고, 게임이 전송한 점수와 남은 탄 수를 블루투스로 앱에 중계합니다. 앱은 점수와 남은 탄 수를 표시하고, 탄을 모두 소진하면 `RELOAD REQUIRED`를 표시합니다


## 👥 팀원 및 담당 파트

| 팀원 | 담당 파트 및 주요 역할 |
| --- | --- |
| **장민준**([@nacho2407](https://github.com/nacho2407)) | 프로젝트 기획, [게임](./game/README.md) - 초기 시스템과 통신 명세, Unity 게임 구현 |
| **김한솔**([@Dungsoljoly](https://github.com/Dungsoljoly)) | 팀장, 임베디드 - 펌웨어 초기 구현, 조도 센서 샘플링, 명중 판정을 위한 밝기 측정 |
| **정유진**([@yujinee213](https://github.com/yujinee213)) | 모바일 앱 - Android 앱 구현 |
| **송승우**([@hardjava](https://github.com/hardjava)) | 임베디드 - 컨트롤러 개발(트리거, 진동 모터), 시리얼과 블루투스 통신 |


## 🧑‍💻 담당 작업 상세

- 게임에 대한 자세한 내용은 [게임 README](./game/README.md) 참고


### 프로젝트 기획

- **목표**

  조도 센서로 화면 속 목표의 명중을 판정하는 게임을 제안하고, 보드, 게임, 앱의 역할과 통신 내용을 정의합니다

- **구현 내용**

  초기 명세에서 시스템을 보드, 게임, 앱으로 분리했습니다. 보드는 센서 입력을, 게임은 화면과 진행을, 앱은 상태 표시를 담당합니다. 보드가 트리거를 누른 순간의 밝기를 전송하면 게임이 화면을 전환하고, 보드가 이어서 120 ms 동안 밝기를 측정하는 흐름도 이 명세에서 정의했습니다

  통신 메시지는 사람이 읽을 수 있는 문자열로 정의하고, 사격 메시지에는 몇 번째 사격인지 나타내는 번호를 포함했습니다. 앱은 PC와 직접 연결하지 않고, 게임이 주기적으로 전송하는 상태를 보드가 블루투스로 중계합니다. 최종 구현은 메시지 형식이 명세와 다르고 명중 판정을 보드 대신 게임이 담당하지만, 시스템을 세 부분으로 분리한 구조와 120 ms의 측정 구간은 명세를 따릅니다


### 명중 판정 방식 설계

- **목표**

  화면의 암전과 조도 센서의 측정 구간을 맞추어, 컨트롤러가 오리를 조준했는지 밝기 값으로 판정합니다

- **구현 내용**

  게임은 트리거 값을 수신하면 검은 화면과 흰색 히트 박스를 동시에 표시하고, 측정값을 수신할 때까지 유지합니다. 조도 센서의 값은 밝을수록 낮습니다. 따라서 검은 영역을 조준하면 암전 구간의 값이 크게 상승하고, 흰색 히트 박스를 조준하면 거의 상승하지 않습니다. 트리거 값에서 측정값을 뺀 차이가 임계값 이상이면 명중으로 판정합니다

  NES Zapper도 화면을 암전하고 목표만 밝게 표시한 뒤 센서가 측정한 밝기 차이로 명중을 판정합니다. 원본은 검은 화면을 한 프레임 표시한 뒤 목표를 한 프레임씩 밝게 표시하지만, 이 프로젝트는 검은 화면과 히트 박스를 동시에 표시하고 트리거를 누른 순간의 값과 이후 120 ms 동안 측정한 값을 비교합니다

- **어려웠던 점과 해결**

  적절한 임계값이 플레이 환경에 따라 크게 달라져, 고정된 값으로는 대응하기 어려웠습니다. 이를 해결하기 위해 게임의 설정 화면에서 밝기 임계값을 직접 변경할 수 있게 했습니다. 컨트롤러로 플레이할 때는 점수 대신 마지막 사격의 밝기 차이를 화면에 표시하므로, 이 값을 기준으로 임계값을 조정할 수 있습니다

- **한계**

  LED 모니터에서는 암전된 부분과 히트 박스의 밝기 차이가 크지 않아 명중 판정의 정확도가 높지 않습니다. 센서가 밝기 변화를 측정할 시간을 확보하기 위해 화면을 약 120 ms 동안 암전하므로, 원본보다 암전이 길어 사격할 때마다 화면이 깜빡이는 것이 눈에 띌 수 있습니다

- **관련 코드**

  [`game/Assets/Scripts/GameManager.cs`](./game/Assets/Scripts/GameManager.cs)


## 🛠️ 기술 스택

### 임베디드

- **Language**: C

- **MCU**: STM32F107VC(ARM Cortex-M3, 72 MHz)

- **Communication**: Bluetooth SPP, UART

- **Libraries**: CMSIS, STM32F10x Standard Peripherals Library


### 게임

- **Language**: C#

- **Engine**: Unity 6.7 LTS(Universal Render Pipeline 2D)

- **Communication**: UART

- **Libraries**: Input System, System.IO.Ports, TextMesh Pro


### 모바일 앱

- **Language**: Kotlin

- **Platform**: Android

- **UI**: Jetpack Compose

- **Communication**: Bluetooth SPP


## 🖥️ 구조

```mermaid
flowchart LR
    subgraph Controller[컨트롤러]
        Trigger["터치 센서(트리거)"]
        Light[조도 센서]
        Motor[진동 모터]
    end
    Board[STM32 보드]
    Game["PC 게임(Unity)"]
    App[Android 앱]

    Trigger -->|외부 인터럽트| Board
    Light -->|ADC, DMA| Board
    Board -->|GPIO| Motor
    Board -->|"TYPE=100, TYPE=102(시리얼)"| Game
    Game -->|"TYPE=200(시리얼)"| Board
    Board -->|"TYPE=200(블루투스)"| App
```

- 동작 흐름

    1. 트리거를 누르면 보드가 진동 모터를 구동하고, 그 순간의 밝기를 `TYPE=100` 메시지로 게임에 전송합니다

    2. 게임이 화면을 암전하고 오리의 위치에 흰색 히트 박스를 표시합니다

    3. 보드가 트리거를 누른 시점부터 120 ms 동안 측정한 센서 값의 최댓값을 `TYPE=102` 메시지로 게임에 전송합니다

    4. 게임이 두 값의 차이를 임계값과 비교하여 명중을 판정하고 화면을 복원합니다

    5. 게임이 0.5초마다 점수와 남은 탄 수를 `TYPE=200` 메시지로 전송하고, 보드가 이를 블루투스로 앱에 중계합니다


### 통신 규격

모든 통신의 속도는 115200 bps이며, 한 줄에 메시지 하나를 전송합니다.

| 방향 | 메시지 | 전송 시점 |
| --- | --- | --- |
| **보드 → 게임** | `TYPE=100;SEQ=<번호>;AMB=<밝기>` | 트리거를 누른 순간. 밝기는 최근 8개 샘플의 평균 |
| **보드 → 게임** | `TYPE=102;SEQ=<번호>;AMB=<밝기>` | 트리거를 누르고 120 ms 뒤. 밝기는 이 구간에서 측정한 값의 최댓값 |
| **게임 → 보드 → 앱** | `TYPE=200;SCORE=<점수>;SHOTS=<남은 탄 수>` | 0.5초마다. 보드는 수신한 내용을 앱에 중계하고 게임에도 다시 전송 |

- `SEQ`는 몇 번째 사격인지 나타내는 번호이고, `AMB`는 조도 센서의 ADC 값으로 밝을수록 낮습니다

- 게임은 `TYPE=100의 AMB - TYPE=102의 AMB >= 임계값`이면 명중으로 판정합니다. 임계값의 기본값은 -20입니다


## 📁 디렉토리 구조

```
stm32-duck-hunt/
├── app/                    // Android 앱
├── docs/
│   └── media/              // README 미디어
├── embedded/
│   ├── CoreSupport/        // CMSIS
│   ├── Libraries/          // CMSIS와 STM32F10x Standard Peripherals Library
│   └── user/               // 펌웨어
└── game/
    ├── Assets/             // 게임 코드와 에셋
    ├── Docs/               // 게임 README 미디어
    ├── Packages/           // Unity 패키지 목록
    ├── ProjectSettings/    // Unity 프로젝트 설정
    └── ThirdParty/         // 라이브러리의 라이선스 원문
```


## ❓ 빌드 및 실행

- 앱과 임베디드는 이 저장소만으로 빌드할 수 없습니다


## 📄 서드파티 라이브러리

| 이름 | 저작자 | 버전 | 라이선스 |
| --- | --- | --- | --- |
| **[CMSIS](https://www.arm.com/technologies/cmsis)** | ARM Limited | 1.30 | [ARM Limited 라이브러리 라이선스](./embedded/CoreSupport/core_cm3.h) |
| **[STM32F10x Standard Peripherals Library](https://www.st.com/en/embedded-software/stsw-stm32054.html)** | STMicroelectronics | 3.5.0 | [STMicroelectronics 라이브러리 라이선스](./embedded/user/stm32f10x_it.c) |


## 📚 참고 자료

- Nintendo, [Duck Hunt](https://www.nintendo.com/jp/famicom/software/hvc-dh/index.html), 1984

- Daniel The Fox, [Duck Hunt Remastered](https://danielthefox.itch.io/duck-hunt-remastered)


## ⚖️ 라이선스

이 저장소의 코드와 자료 중 장민준이 작성한 부분은 MIT 라이선스로 공개하며, 다른 기여자가 작성한 부분의 권리는 각 기여자에게 있습니다. 서드파티 라이브러리와 에셋, 강의에서 제공한 자료는 각 권리자의 조건을 따릅니다. 이 프로젝트는 Nintendo와 관련이 없고 Nintendo의 공식 승인을 받지 않았습니다. 자세한 내용은 [LICENSE](./LICENSE)를 확인해 주세요.


## 📬 연락처

문의는 장민준(jmj0ok@gmail.com)에게 연락해 주세요.
