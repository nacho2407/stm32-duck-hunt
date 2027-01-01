# 🎯 stm32-duck-hunt-game

[한국어](./README.md) | **English**

***Retro Duck Hunting Game Built with Unity***

![game-0.png](./Docs/media/game-0.png)

![game-1.png](./Docs/media/game-1.png)

![game-2.gif](./Docs/media/game-2.gif)

A **2D shooting game** in which the player shoots ducks that fly up from the grass. It can be played with a mouse, or by aiming at the screen with a **controller connected to an STM32 board**.


## 🎮 Project Overview

- The player has **three shots** for each duck. Each duck hit makes the next duck faster, and the game ends when all three shots miss

- Hitting a duck with fewer shots earns a higher score, and **consecutive first-shot hits** earn bonus points


## 📏 Game Rules

- The duck's speed starts at 8 and increases by 2 each time a duck is hit

- The score for a hit is calculated as `(100 + speed x 10) x multiplier + streak bonus`

| Hitting Shot | Multiplier |
| --- | --- |
| **First** | 3 |
| **Second** | 2 |
| **Third** | 1 |

- The streak bonus starts from the second duck in a row hit with the first shot and increases by 100 points each time, such as 100 and then 200 points. It resets if even one shot misses


## ✨ Features

- **Dog and Duck Animations**

  When the game starts, the dog appears, sniffs around, and jumps into the grass, and then a duck flies up. If the duck is hit, the dog appears holding the duck, and if all three shots miss, the dog laughs after the duck flies away

- **Difficulty That Increases with Speed**

  The duck bounces off the boundaries of its movement area and randomly changes direction in flight. The faster it is, the more often it changes direction

- **Mouse and Controller Input**

  With either input, a shot blacks out the screen for about 120 ms and displays a white hit box at the duck's position. Hits are detected from the clicked position for the mouse, and from the brightness difference measured by the light sensor for the controller

- **Serial Settings Screen**

  The port connected to the board, the baud rate, and the brightness threshold used for hit detection can be changed in the game


## 🧑‍💻 Work Details

### Game Flow and Hit Detection

- **Goal**

  Manage the game state so that shooting, hit detection, and animations run in a fixed order without overlapping

- **Implementation**

  `GameManager` divides the game state into `idle`, `wait`, `playing`, and `over`, and processes shot input only in the `playing` state. When a shot is fired, it switches the state to `wait`, runs hit detection and animations in order with coroutines, and then switches back to `playing`, so the next shot is not processed until the animations finish

  `clickHitTest()` handles mouse input. It blacks out the screen and, 120 ms later, casts a ray at the clicked position to check whether it intersects the hit box. `serialHitTest()` handles controller input. It waits until the measured value from the board is received, and then compares its difference from the trigger value with the threshold. The duck stops during the blackout, so hits are detected based on its position at the moment of the shot

- **Related Code**

  [`Assets/Scripts/GameManager.cs`](./Assets/Scripts/GameManager.cs), [`Assets/Scripts/ScoreTextController.cs`](./Assets/Scripts/ScoreTextController.cs)


### Duck and Dog Movement

- **Goal**

  Make the duck fly along unpredictable paths within the screen, and raise the difficulty with each hit

- **Implementation**

  `DuckController.fly()` calculates the left, right, and top boundaries from the area visible to the camera and the size of the duck, and uses a fixed value at the height of the grass as the bottom boundary. When the duck reaches a boundary, its movement direction is reversed. Once 1 second has passed since the duck started flying or randomly changed direction, a new direction is chosen with a low probability every frame, and this probability increases with the duck's speed. The horizontal and upward flight animations are switched according to the slope of the movement direction

  `DogController` implements the scenes in which the dog searches for the duck, holds up the duck, and laughs as separate coroutines. It changes the sorting layer for each scene, so the dog is displayed in front of the grass while walking and behind the grass after jumping in

- **Related Code**

  [`Assets/Scripts/DogController.cs`](./Assets/Scripts/DogController.cs), [`Assets/Scripts/DuckController.cs`](./Assets/Scripts/DuckController.cs)


### Serial Communication and Settings

- **Goal**

  Pass the brightness values sent by the board to hit detection, allow the port and threshold to be changed without modifying the code, and build for both Windows and macOS from the same code

- **Implementation**

  `SerialManagerWin64` opens the serial port and receives messages line by line on a separate thread, adding them to a queue. The Unity API can only be called from the main thread, so `Update()` takes messages out of the queue, parses them, and passes the brightness values to `SerialIPC`. `SerialIPC` stores separately whether the trigger value and the measured value have been received. When a new trigger value is received, any remaining measured value is discarded so that the next shot is not judged with an old value. A coroutine sends the score and remaining shots to the board every 0.5 seconds

  `UIManager` refreshes the port list each time the settings screen is opened, and saves the selected values to `GameConfig` when `APPLY` is pressed. The port is opened when `START` is pressed. If the port cannot be opened, the game only logs a warning and starts, so it can be played with a mouse in an environment without the controller

  The macOS build does not support serial communication. To avoid modifying the code for each platform, preprocessor directives skip the connection only on macOS. The screen displays the brightness difference of the last shot when the serial port is connected, and the score when it is not

- **Related Code**

  [`Assets/Scripts/GameConfig.cs`](./Assets/Scripts/GameConfig.cs), [`Assets/Scripts/SerialIPC.cs`](./Assets/Scripts/SerialIPC.cs), [`Assets/Scripts/SerialManagerWin64.cs`](./Assets/Scripts/SerialManagerWin64.cs), [`Assets/Scripts/UIManager.cs`](./Assets/Scripts/UIManager.cs)


## 🛠️ Tech Stack

- **Language**: C#

- **Engine**: Unity 6.7 LTS (Universal Render Pipeline 2D)

- **Libraries**: Input System, System.IO.Ports, TextMesh Pro


## 🖥️ Architecture

```mermaid
flowchart LR
    Mouse[Mouse] --> Manager[GameManager]
    Board[STM32 board] <-->|Serial| Serial[SerialManagerWin64]
    Serial -->|Brightness values| IPC[SerialIPC]
    IPC --> Manager
    Manager -->|Score, remaining shots| Serial
    UI[UIManager] -->|Start game| Manager
    UI -->|Open port| Serial
    UI -->|Save settings| Config[GameConfig]
    Config -->|Port, baud rate| Serial
    Config -->|Threshold| Manager
    Manager --> Duck[DuckController]
    Manager --> Dog[DogController]
    Manager --> Score[ScoreTextController]
```

- Flow

    1. When `START` is pressed, `UIManager` opens the serial port and starts the game

    2. `GameManager` runs the dog's entrance animation, and then spawns a duck and processes shot input

    3. When a shot is fired, the screen is blacked out, a hit box is displayed, and then a hit is detected

    4. On a hit, the score is added, and a faster duck is spawned after the animation finishes

    5. If all three shots miss, the game ends, and clicking the screen returns to the title screen


## 📁 Directory Structure

```
game/
├── Assets/
│   ├── Animations/     // Dog and duck animations
│   ├── Arts/           // Logo and sprites
│   ├── Audios/         // Background music and sound effects
│   ├── Fonts/          // Game font
│   ├── Plugins/        // System.IO.Ports
│   ├── Prefabs/        // Buttons and score display
│   ├── Scenes/         // Game scene
│   ├── Scripts/        // Game code
│   ├── Settings/       // Universal Render Pipeline settings
│   └── TextMesh Pro/   // TextMesh Pro default resources
├── Docs/
│   └── media/          // README media
├── Packages/           // Unity package list
├── ProjectSettings/    // Unity project settings
└── ThirdParty/         // Library license texts
```


## ❓ Build and Run

### Running the Release Build

1. Run `stm32-duck-hunt.exe`

- Requirements

    - Windows 10 (21H1 or later) / 11 (x64)


### Building from Source

- Requirements

    - Unity 6.7 LTS (6000.7.1f1)

    - Unity build modules for the target platforms (Windows / macOS)

1. Open the `game` folder in Unity Hub

2. Select the target platform in `File > Build Profiles`

3. Press `Build`, and then run the build

- Notes

    - `Api Compatibility Level` must be `.NET Framework` to use `System.IO.Ports`

    - The macOS build does not support serial communication, so it can only be played with a mouse


## 🕹️ Controls

| Input | Action |
| --- | --- |
| **Left mouse button** | Shoot, or return to the title screen after the game ends |
| **Controller trigger** | Shoot |
| **Esc** | Quit the game |


## 🔌 Serial Settings

These settings are only needed when playing with the controller. Change the values in `SERIAL SETTINGS` on the title screen and press `APPLY`.

| Item | Default | Description |
| --- | --- | --- |
| **SERIAL PORT** | - | The port connected to the board |
| **Baud Rate** | 115200 | Matches the firmware, so it does not need to be changed |
| **Threshold** | -20 | The brightness difference used as the threshold for hit detection. Lower values make hits easier to register |

- The screen displays the brightness difference each time the controller is fired. Set `Threshold` between the values shown when aiming at the duck and when missing it

- While playing with the controller, the score and remaining shots can be checked in the mobile app

- Select a port and press `APPLY`, and then press `START` to connect


## 📄 Third-Party Libraries

| Name | Author | Version | License |
| --- | --- | --- | --- |
| **[System.IO.Ports](https://www.nuget.org/packages/System.IO.Ports)** | .NET Foundation and Contributors | 10.0.1 | [MIT License](./ThirdParty/System.IO.Ports/LICENSE.TXT) |
| **[TextMesh Pro](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/TextMeshPro/index.html)** | Unity Technologies | - | [Unity Companion License](https://unity.com/legal/licenses/unity-companion-license) |


## 🎨 Third-Party Assets

| Name | Author | License |
| --- | --- | --- |
| **[Barn Job](https://freesound.org/people/ADnova/sounds/361342/)** | ADnova | [Creative Commons Zero v1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) |
| **[bell ding 2.wav](https://freesound.org/people/5ro4/sounds/611112/)** | 5ro4 | [Creative Commons Zero v1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) |
| **[BigBlueTerm437 Nerd Font Mono](https://github.com/ryanoasis/nerd-fonts)** | Nerd Fonts, VileR ([original](https://int10h.org/blog/2015/12/bigblue-terminal-oldschool-fixed-width-font/)) | [Creative Commons Attribution Share Alike 4.0 International](./Assets/Fonts/BigBlueTerminal/LICENSE.TXT) |
| **[Chuckles_man_grinning_sqeeek.wav](https://freesound.org/people/sqeeeek/sounds/380101/)** | sqeeeek | [Creative Commons Zero v1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) |
| **[Dog_Bark.wav](https://freesound.org/people/michael_grinnell/sounds/464400/)** | michael_grinnell | [Creative Commons Zero v1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) |
| **[Duck Hunt Remastered Sprites](https://github.com/Daniel-The-Fox/duck-hunt-remastered)** | Daniel The Fox, Pik ([original](https://www.spriters-resource.com/custom_edited/duckhuntcustoms/asset/63915/)) | [The Spriters Resource Sprite License](https://www.spriters-resource.com/page/tou/) |
| **[Ducks](https://freesound.org/people/D4XX/sounds/607226/)** | D4XX | [Creative Commons Zero v1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) |
| **[Flapping Foley](https://freesound.org/people/bbrocer/sounds/381954/)** | bbrocer | [Creative Commons Zero v1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) |
| **[Liberation Sans](https://github.com/liberationfonts/liberation-fonts)** | Google Corporation, Red Hat, Inc. | [SIL Open Font License 1.1](./Assets/TextMesh%20Pro/Fonts/LiberationSans%20-%20OFL.txt) |
| **[Screaming Duck](https://freesound.org/people/D4XX/sounds/607225/)** | D4XX | [Creative Commons Zero v1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) |
| **[Shotgun Shot 03.wav](https://freesound.org/people/LilMati/sounds/473846/)** | LilMati | [Creative Commons Zero v1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) |

- The sprites and sounds are used as modified by Daniel The Fox for [Duck Hunt Remastered](https://github.com/Daniel-The-Fox/duck-hunt-remastered)


## 📚 References

- Nintendo, [Duck Hunt](https://www.nintendo.com/jp/famicom/software/hvc-dh/index.html), 1984

- Daniel The Fox, [Duck Hunt Remastered](https://danielthefox.itch.io/duck-hunt-remastered)


## ⚖️ License

The code and materials in this directory are released under the MIT License. Third-party libraries and assets are governed by the terms of their respective rights holders listed in the tables above. See [LICENSE](../LICENSE) for details.
