# Run SwarmControl

Use a Windows PC for the full apparatus. The included OpenZen native library is a Windows DLL. Both interfaces use the same PC-connected headset, rear-agent view, and course scenes.

## Open the project

1. In Unity Hub, add the repository’s `unity` directory. Use editor version **2022.3.62f3** and allow the Unity Package Manager to restore the locked dependencies.
2. Connect the Quest to the PC and start its PC VR session. In the editor, check that **XR Plug-in Management** has the project’s **OpenXR** loader enabled for the desktop target.
3. Open **Assets → Scenes → Scene Selector**. On the **SceneSelector** object, choose a **Starting Course** and a **Control Interface** before pressing Play. The launcher loads the course and its shared **Setup** scene together.

## Body motion

1. Pair the LPMS-B2 with the PC and mount it on the chest in the orientation illustrated in the README. Open **Assets → Scenes → Setup** in edit mode. On **InputManager**, locate the **Open Zen Move Object** component referenced by **IMU Movement Input → Open Zen IMU**. Set the transport to **Bluetooth** and enter your sensor’s identifier. The other two OpenZen components belong to alternate input hardware and can stay unconfigured. Save the scene locally.
2. Reopen **Scene Selector**, select **Body Motion** and **Practice**, then press **Play**. Confirm that the headset and both controllers are tracked and that the Console reports the IMU connection. Sit in a comfortable neutral posture and keep the chair and headset tracking origin fixed.
3. Focus the Game view and press **V**. Follow the prompts for five torso poses, three head-yaw poses, two hand-separation poses, and three hand-height poses. **Space** advances the current countdown and **Escape** cancels calibration. If the simulator reports a missing input, reconnect it and press **V** to begin again. Wait for the completion message.
4. Press **P** to release the swarm. Try each command on the practice course. Leaning forward should move the formation toward the center of the displayed view. At neutral head yaw, the view should stop turning. Increasing hand separation should expand the formation.
5. Keep the same seated setup for the two courses. A completed calibration is reused across course transitions in the same Play session.

## Transmitter

1. Connect the Taranis X9D Plus by USB in joystick mode and select **Transmitter** in the launcher. Center the sticks and set the throttle to its midpoint for zero vertical velocity.
2. Start **Practice**, focus the Game view, and press **P**. Check forward and lateral travel, altitude, yaw, and spacing individually against the README mapping.
3. If an axis moves in the wrong direction, inspect the transmitter’s channel assignments and Unity’s **Project Settings → Input Manager**. The bindings are `Horizontal`, `Vertical`, `Throttle`, `JoystickRightHorizontal`, and `LR`. The transmitter uses a fixed mapping across operators.

## Courses and local outputs

| Scene | Purpose |
| --- | --- |
| Practice | Familiarization with movement, yaw, and spacing |
| Course1 | Seven gates with a left turn |
| Course2 | Seven gates with a right turn |

The first agent to enter the start gate starts the timer. The first agent to reach the finish gate stops it, even if stars remain or part of the swarm is disconnected. Crashes are counted separately from traversal time. Practice advances to Course 1, Course 1 advances to Course 2, and finishing Course 2 ends the sequence. **R** reloads the current course. You can also stop Play and select either course directly.

The recorder writes JSON for your own session under `unity/Assets/Trajectories/` in the editor. A completed calibration can save a local profile under `unity/Assets/CalibrationProfiles/`. Both directories are ignored by Git. The recorder and calibration controls live on the shared Setup scene.
