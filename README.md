# Body-Motion Control of a Simulated Aerial Swarm from a First-Person View

**Yang Chen¹, Darius Giannoli¹, and Dario Floreano**  
Laboratory of Intelligent Systems, EPFL, Lausanne, Switzerland  
¹ Equal contribution

[Read the paper](https://arxiv.org/abs/2609.18881) · [Watch the demonstration](https://www.youtube.com/playlist?list=PLTn4QPxGFMEU) · [Run the simulator](docs/setup.md) · [Cite this work](CITATION.cff)

SwarmControl is the Unity simulator for a study of how one seated operator can steer a 15-agent aerial swarm through a first-person view (FPV). The operator can lean to travel, turn their head to rotate the view, and move their hands to change altitude and formation spacing. A conventional transmitter controls the same five commands. Both interfaces use the same swarm controller and stereoscopic view from an agent at the rear of the formation.

![The rear-agent headset view, a seated operator using the body-motion interface, and an operator using the transmitter.](docs/figures/interfaces.png)

## How the two interfaces work

| Swarm command | Body motion | FrSky Taranis X9D Plus |
| --- | --- | --- |
| Forward or backward velocity | Lean forward or back | Right stick, vertical |
| Lateral velocity | Lean left or right | Right stick, horizontal |
| Vertical velocity | Raise or lower both hands | Left stick, throttle |
| View yaw rate | Turn the head left or right | Left stick, horizontal |
| Target agent spacing | Move the hands apart or together | Right rotary knob |

A chest-mounted LPMS-B2 inertial sensor measures torso inclination. The Meta Quest 3S tracks head yaw and the positions of two handheld controllers. A guided calibration measures the operator’s neutral posture and comfortable movement limits. Returning to neutral stops the corresponding rate command. Hand separation sets a target spacing between 1 and 5 m. Forward and lateral motion follow the displayed heading, including after a turn or a change of focal agent.

![The paper’s control mappings and diagrams of planar motion, vertical motion, spacing, and view rotation.](docs/figures/mappings.png)

## Task and findings

Fourteen participants used both interfaces. They practiced with each interface before navigating two three-dimensional courses. Each course had seven gates and a 90° turn. The task was to finish quickly, pass near gate centers, collect stars distributed across the openings, and keep the swarm together. Any agent could collect a star, so the task required control of the whole formation.

![Layouts of the two study courses, with gate order and direction of travel.](docs/figures/courses.png)

Compared with the transmitter, body-motion control reduced completion time by **19.4%** and centroid path length by **7.0%**. Delivered-command variation was **88.8% lower**, and multiple commands changed together more often. Those command measures describe the complete interfaces, including their calibration and filtering. All 14 participants reported higher physical demand with body motion. The study detected no difference in overall workload, usability, gate-centering error, collection yield, crashes, or disconnections. [Paper and methods](https://arxiv.org/abs/2609.18881)

## Run the simulator

1. Add the [unity project](unity) to Unity Hub and open it with **Unity 2022.3.62f3**. The full body-motion setup uses a Windows PC, a PC-connected Quest headset and controllers, and a chest IMU. The transmitter condition uses the headset and a USB transmitter.
2. Configure the devices for your interface using the [setup guide](docs/setup.md). Open **Assets → Scenes → Scene Selector**. Select the **SceneSelector** object and choose **Control Interface** and **Starting Course** in the Inspector.
3. Press **Play** with **Practice** selected. In body-motion mode, press **V** and follow the headset calibration prompts. Press **P** in the Game view to release the swarm. The start gate begins the timed traversal.

## Where to find the implementation

| Paper element | Project source |
| --- | --- |
| Course layouts and shared setup | [Unity scenes](unity/Assets/Scenes) |
| Body-motion and transmitter commands | [Input sources](unity/Assets/_Scripts/_Controls/InputSources) and [input fusion](unity/Assets/_Scripts/_Controls/InputFusion/InputFusionManager.cs) |
| Participant-specific mapping | [Guided calibration](unity/Assets/_Scripts/_Controls/Calibration/MetaQuestCalibrationFlow.cs) |
| Collective motion and focal view | [Swarm model](unity/Assets/_Scripts/Drones/swarmModel.cs) and [camera control](unity/Assets/_Scripts/_Controls/CameraControl) |

## Citation and acknowledgments

Yang Chen, Darius Giannoli, and Dario Floreano. “Body-Motion Control of a Simulated Aerial Swarm from a First-Person View.” arXiv:2609.18881, 2026. [Paper](https://arxiv.org/abs/2609.18881) · [Machine-readable citation](CITATION.cff)

The Swiss National Science Foundation supported this work under grant 200020_212077. The EPFL Human Research Ethics Committee approved the study under application HREC 092-2023. The apparatus and course illustrations above come from the authors’ manuscript. [Software and asset credits](docs/credits.md)
