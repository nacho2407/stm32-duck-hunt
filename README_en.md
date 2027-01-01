# 🦆 stm32-duck-hunt

[한국어](./README.md) | **English**

***Pusan National University, School of Computer Science and Engineering, Embedded System Design & Lab (Fall 2025): Sensor-Based Retro Duck Hunting Game***

2025.10. ~ 2025.12.

Team 1: 장민준 ([@nacho2407](https://github.com/nacho2407)), 김한솔 ([@Dungsoljoly](https://github.com/Dungsoljoly)), 정유진 ([@yujinee213](https://github.com/yujinee213)), 송승우 ([@hardjava](https://github.com/hardjava))

A retro shooting game in which the player shoots ducks on a monitor with a gun-shaped controller. The **STM32 board** sends the screen brightness measured by a light sensor, the **Unity game** uses it to detect hits, and the **Android app** displays the score and remaining shots received over Bluetooth.


## 🎮 Project Overview

- This game was created as the **term project for an undergraduate course, Embedded System Design & Lab**. It integrates an MCU-based development board, a PC game, and a mobile app into a single system, implementing an end-to-end architecture that spans sensor data collection, real-time processing, communication relay, and game logic

- It was inspired by a game (Nintendo's Duck Hunt, 1984) that implemented **optoelectronic hit detection** by creatively using lightweight hardware comparable to a modern MCU, at a time when computing resources were limited

- When the player shoots, the game blacks out the screen and brightly displays only the target, and then **detects a hit from the brightness difference measured by the light sensor**


## 📸 Preview

![0.jpg](./docs/media/0.jpg)

![1.jpg](./docs/media/1.jpg)

![2.gif](./docs/media/2.gif)

![game-2.gif](./game/Docs/media/game-2.gif)


## ✨ Features

- **Light Sensor-Based Hit Detection**

  When the trigger is pressed, the game blacks out the screen for about 120 ms and displays only a white hit box at the duck's position. The board measures the brightness during this period, and the game compares it with the brightness at the moment the trigger was pressed to detect a hit

- **Controller Build**

  A light sensor, a touch sensor used as the trigger, and a vibration motor are mounted in a gun-shaped frame. The vibration motor runs briefly on each shot

- **Game and App Integration Through the Board**

  The board sends controller input to the game over serial communication, and relays the score and remaining shots sent by the game to the app over Bluetooth. The app displays the score and remaining shots, and displays `RELOAD REQUIRED` when no shots are left


## 👥 Team

| Member | Responsibilities |
| --- | --- |
| **장민준** ([@nacho2407](https://github.com/nacho2407)) | Project planning, [Game](./game/README_en.md) - Initial system and communication specification, Unity game implementation |
| **김한솔** ([@Dungsoljoly](https://github.com/Dungsoljoly)) | Team leader, Embedded - Initial firmware implementation, light sensor sampling, brightness measurement for hit detection |
| **정유진** ([@yujinee213](https://github.com/yujinee213)) | Mobile app - Android app implementation |
| **송승우** ([@hardjava](https://github.com/hardjava)) | Embedded - Controller development (trigger, vibration motor), serial and Bluetooth communication |


## 🧑‍💻 Work Details

- See the [Game README](./game/README_en.md) for details about the game


### Project Planning

- **Goal**

  Propose a game that uses a light sensor to detect hits on an on-screen target, and define the roles of the board, game, and app and the data they exchange

- **Implementation**

  The initial specification divided the system into the board, the game, and the app. The board handles sensor input, the game handles the screen and game flow, and the app displays the status. The specification also defined the sequence in which the board sends the brightness at the moment the trigger is pressed, the game switches the screen, and the board then measures the brightness for 120 ms

  Messages were defined as human-readable strings, and each shot message includes a number that identifies the shot. The app does not connect directly to the PC. Instead, the board relays the status sent periodically by the game over Bluetooth. In the final implementation, the message format differs from the specification and the game detects hits instead of the board, but the three-part structure of the system and the 120 ms measurement period follow the specification


### Hit Detection Design

- **Goal**

  Align the screen blackout with the measurement period of the light sensor, and determine from the brightness values whether the controller was aimed at the duck

- **Implementation**

  When the game receives the trigger value, it displays a black screen and a white hit box at the same time and keeps them until it receives the measured value. The light sensor value is lower when the light is brighter. Therefore, aiming at the black area greatly raises the value during the blackout, while aiming at the white hit box barely raises it. If the trigger value minus the measured value is greater than or equal to the threshold, the shot is judged as a hit

  The NES Zapper also blacks out the screen, brightly displays only the target, and detects a hit from the brightness difference measured by its sensor. The original displays a black screen for one frame and then brightly displays each target for one frame, whereas this project displays the black screen and the hit box at the same time and compares the value at the moment the trigger was pressed with the value measured over the following 120 ms

- **Challenges and Solutions**

  The appropriate threshold varied greatly with the play environment, so a fixed value could not cover every case. To solve this, the brightness threshold can be changed directly on the game's settings screen. When playing with the controller, the screen displays the brightness difference of the last shot instead of the score, so the threshold can be adjusted based on this value

- **Limitations**

  On LED monitors, the brightness difference between the blacked-out area and the hit box is small, so hit detection is not very accurate. The screen is blacked out for about 120 ms to give the sensor time to measure the brightness change, so the blackout is longer than in the original, and the screen flicker on each shot may be noticeable

- **Related Code**

  [`game/Assets/Scripts/GameManager.cs`](./game/Assets/Scripts/GameManager.cs)


## 🛠️ Tech Stack

### Embedded

- **Language**: C

- **MCU**: STM32F107VC (ARM Cortex-M3, 72 MHz)

- **Communication**: Bluetooth SPP, UART

- **Libraries**: CMSIS, STM32F10x Standard Peripherals Library


### Game

- **Language**: C#

- **Engine**: Unity 6.7 LTS (Universal Render Pipeline 2D)

- **Communication**: UART

- **Libraries**: Input System, System.IO.Ports, TextMesh Pro


### Mobile App

- **Language**: Kotlin

- **Platform**: Android

- **UI**: Jetpack Compose

- **Communication**: Bluetooth SPP


## 🖥️ Architecture

```mermaid
flowchart LR
    subgraph Controller[Controller]
        Trigger["Touch sensor (trigger)"]
        Light[Light sensor]
        Motor[Vibration motor]
    end
    Board[STM32 board]
    Game["PC game (Unity)"]
    App[Android app]

    Trigger -->|External interrupt| Board
    Light -->|ADC, DMA| Board
    Board -->|GPIO| Motor
    Board -->|"TYPE=100, TYPE=102 (serial)"| Game
    Game -->|"TYPE=200 (serial)"| Board
    Board -->|"TYPE=200 (Bluetooth)"| App
```

- Flow

    1. When the trigger is pressed, the board drives the vibration motor and sends the brightness at that moment to the game as a `TYPE=100` message

    2. The game blacks out the screen and displays a white hit box at the duck's position

    3. The board sends the maximum sensor value measured over the 120 ms after the trigger was pressed to the game as a `TYPE=102` message

    4. The game compares the difference between the two values with the threshold to detect a hit, and restores the screen

    5. The game sends the score and remaining shots as a `TYPE=200` message every 0.5 seconds, and the board relays it to the app over Bluetooth


### Communication Protocol

All communication runs at 115200 bps, with one message per line.

| Direction | Message | Sent |
| --- | --- | --- |
| **Board → Game** | `TYPE=100;SEQ=<number>;AMB=<brightness>` | When the trigger is pressed. The brightness is the average of the last 8 samples |
| **Board → Game** | `TYPE=102;SEQ=<number>;AMB=<brightness>` | 120 ms after the trigger is pressed. The brightness is the maximum value measured during this period |
| **Game → Board → App** | `TYPE=200;SCORE=<score>;SHOTS=<remaining shots>` | Every 0.5 seconds. The board relays what it receives to the app and also sends it back to the game |

- `SEQ` is a number that identifies the shot, and `AMB` is the ADC value of the light sensor, which is lower when the light is brighter

- The game judges a shot as a hit if `AMB of TYPE=100 - AMB of TYPE=102 >= threshold`. The default threshold is -20


## 📁 Directory Structure

```
stm32-duck-hunt/
├── app/                    // Android app
├── docs/
│   └── media/              // README media
├── embedded/
│   ├── CoreSupport/        // CMSIS
│   ├── Libraries/          // CMSIS and STM32F10x Standard Peripherals Library
│   └── user/               // Firmware
└── game/
    ├── Assets/             // Game code and assets
    ├── Docs/               // Game README media
    ├── Packages/           // Unity package list
    ├── ProjectSettings/    // Unity project settings
    └── ThirdParty/         // Library license texts
```


## ❓ Build and Run

- The app and embedded parts cannot be built from this repository alone


## 📄 Third-Party Libraries

| Name | Author | Version | License |
| --- | --- | --- | --- |
| **[CMSIS](https://www.arm.com/technologies/cmsis)** | ARM Limited | 1.30 | [ARM Limited Library License](./embedded/CoreSupport/core_cm3.h) |
| **[STM32F10x Standard Peripherals Library](https://www.st.com/en/embedded-software/stsw-stm32054.html)** | STMicroelectronics | 3.5.0 | [STMicroelectronics Library License](./embedded/user/stm32f10x_it.c) |


## 📚 References

- Nintendo, [Duck Hunt](https://www.nintendo.com/jp/famicom/software/hvc-dh/index.html), 1984

- Daniel The Fox, [Duck Hunt Remastered](https://danielthefox.itch.io/duck-hunt-remastered)


## ⚖️ License

The portions of the code and materials in this repository authored by Jang Minjun are released under the MIT License, and the rights to the portions authored by other contributors belong to the respective contributors. Third-party libraries and assets and materials provided by the course are governed by the terms of their respective rights holders. This project is not affiliated with Nintendo and is not officially endorsed by Nintendo. See [LICENSE](./LICENSE) for details.


## 📬 Contact

For inquiries, please contact Jang Minjun (jmj0ok@gmail.com).
