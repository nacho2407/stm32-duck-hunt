# 블루투스 앱

### `BluetoothManager.kt`
*   **역할**: 블루투스 연결 관리 및 데이터 송수신
*   **핵심 기능**:
    *   `connect()`: 페어링된 HC-06 등 블루투스 모듈과 소켓 연결.
    *   `startListening()`: 수신된 데이터를 버퍼링하여 **줄 단위**(`\n` 기준)로 완전한 메시지를 만듦. (데이터 깨짐 방지)
    *   `sendMessage()`: 앱에서 STM32로 메시지를 전송하는 함수. (Suspend 함수로 구현되어 코루틴 필요, 현재 화면에서는 호출하지 않음)

### `MessageParser.kt`
*   **역할**: 수신 데이터 파싱
*   **동작**:
    *   `"TYPE=200;SCORE=1500;SHOTS=2"` 형식의 문자열을 입력받음.
    *   `SCORE` (점수)와 `SHOTS` (남은 탄 수)를 정수형으로 추출하여 `GameStatus` 객체로 반환.

### `MainActivity.kt` (UI Layer)
*   **역할**: 사용자 인터페이스(UI) 구성
*   **특징**:
    *   **Dashboard**: 현재 점수를 아주 크게, 남은 탄 수를 탄환 그림과 숫자로 표시.
    *   **Visual Warning**: 남은 탄 수가 **0**일 때 숫자 대신 **빨간색** `RELOAD REQUIRED` 문구를 표시.

### 수신 (App <- STM32)
*   **형식**: `TYPE=200;SCORE={점수};SHOTS={남은 탄 수}`
*   **예시**: `TYPE=200;SCORE=100;SHOTS=3`
*   **설명**: PC 게임 -> STM32 -> 앱 순서로 전달되며, 앱은 이를 화면에 갱신합니다. 전체 통신 흐름은 [루트 README](../README.md)에서 확인할 수 있습니다.

### 실행화면

![App Screenshot](../docs/media/0.jpg)

