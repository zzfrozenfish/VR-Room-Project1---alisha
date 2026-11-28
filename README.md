# Interactive VR Room — VR Application Development 3

---

## Table of Contents
1. [Project Overview](#1-project-overview)
2. [Documented Technical Achievements](#2-documented-technical-achievements)
3. [Technical Challenges And Solutions](#3-technical-challenges-and-solutions)
4. [Limitations and Reflection](#4-limitations-and-critical-reflection)
5. [Project Setup And Controls](#5-project-setup-and-controls)

---

## 1. Project Overview

This repository contains two VR prototypes, one VR Room Tutorial Scene, and another Kitchen Scene. This report focuses on the kitchen prototype, demonstrating understanding towards VR interactive tools.

The objective of this prototype is to deliver a tactile culinary sandbox where players are able to physically operate appliances, prepare and cook ingredients, and consume food using VR interactions, supported by immediate visual and 3D spatial audio feedback.

To guide reader through the project, **Section 2** documents the technical systems and custom C# mechanics implemented across the scene. **Section 3** breaks down the key physics, rendering, and XR interaction bugs encountered and resolved during development.**Section 4** evaluates the prototype's limitations, specifically the oversight of a formal VR User Interface, and the reflections on the module's learning outcome.

[Kitchen Overview](docs/images/full_kitchen_scene.png)

---

## 2. Documented Technical Achievements

The prototype combines the core skills learnt from the module tutorials (VR movement, grabables, sockets, activation events, direct and ray interactors, and 3D audios) with my own C# scripts and Unity physics setups.

### 2.1 Physics-Driven Doors and Drawers
I used Unity physics joints so the kitchen furniture feels solid when you pull it with you VR hands:
* **Cabinet Drawer:** I added `ConfigurableJoint` to the drawer so it only slides straight in and out along one axis. By adjusting the damping and setting `XRGrabInteractable` to **Velocity Tracking**, the drawer slides smoothly without flying away.
* **Fridge, Oven, and Microwave Doors:** Each door uses a `HingeJoint` with angle limits so it stops naturally when the door opens or closes. I wrote a small script (`DoorLatch.cs`) that turns on the hinge spring when the door is almost shut. This lets the door stay open while you put food inside the fridge, oven or microwave, then snap tightly closed when you push it shut.

[Physics Joints Setup](docs/images/physics_joint_setup.png)

### 2.2 Working Appliances and Kitchen Environment
Once the doors and drawers worked properly, I scripted the appliances sop they react to user interactions step by step:
* **Microwave (`MicrowaveController.cs`):** The microwave works with three states (`Idle, Running, and Done`). Pressing the small buttons on the microwave picks a cooking time and show it on a TextMeshPro screen that I placed right at the outer layer of a ouput screen. Pressing the button checks that the door is shut, locks the door, turns on an orange window glow, and plays a looping 3D hum. When the timer hits zero, the hum stops, the door unlovks, the window turns back to normal, and any food inside would start steaming. (`HeatableFood.cs`).

[Heatable Food](docs/images/heatable_food.png)

* **Stove and Oven Cooking (`StoveBurner.cs`, `OvenRoaster.cs`):** To ignite the gas stove, you have to hold a lit lighter near the burner while pressing the stove knob. (The lighter is stored inside the drawer next to the stove) Once the stove is lit, it will have flame crackling sound. Pressing the knob again turns the flame and crackling sound off. For the oven, pressing the knob in the center turns on the orange glow and oven sound, and any raw lamb chops placed inside will roast into cooked lamb.

[Oven Roaster](docs/images/oven_roaster.png)

* **Clock, Sun, and Ceiling Fan:** A grabbable remote toggles the ceiling fan and light (RotateObject.cs). I also added a digital clock (`RealTimeClockAndSun.cs`) that reads the real-world time from the computer and rotates the Directional Light so the sunlight matches the time of day.

[Real Time Clock And Sun](docs/images/real_time_clock_and_sun.png)


### 2.3 Water, Steam, Slicing, and Eating
To tie the kitchen together into a cooking loop, I used particle systems and trigeer zones to drive the gameplay:
* **Liquid Filling and Boiling:** Turning on the sink tap or coffee marchine plays liquid particle stream (`ToggleParticle.cs`) with 3D collision turned on. Pots and cups (`FillableContainer.cs`) will detect when droplets hit them and slowly fill up the container. Putting a filled pot on a lit stove burner (`BoilablePot.cs`) heats it until it boils and produces steam.

[Fillable Container](docs/images/fillable_and_boilable_pot.png)

* **Slicing and Eating:** There is a kitchen knife hanging on a wall socket. Touching the whole lamb with the blade (`SliceableObject.cs`) swaps the lamb into individual chop prefabs ready for the oven. Player can pick up food and bring the food up to a `MouthZone`trigger at the Main Camera to eat it (`ConsumableFood.cs`).

[Sliceable Object](docs/images/sliceable_object.png)

[Consumable Food](docs/images/consumable_food.png)

---

## 3. Technical Challenges And Solutions
Building so many connected VR interactions have caused several bugs that took trial and error to solve:
* **Drawer ripping out of the cabinet:** At first, grabbing the drawer pulled it completely off the cabinet. This happened because the joint's `Connected Anchor` was using the wrong coordinates and the grab script was overriding the wrong the limits. Switching to **Velocity Tracking**, turning on **Projection Mode**, and linking the cabinet body as `Connected Body` fixed it.
* **Water poking through the pot and cup not filling:** Moving a full-sized water cylinder up and down caused the bottom to stickout underneath the pot. I fixed this by placing the cylinder inside a bottom `LiquidPivot`.
* **Knife sliding off the wall socker:** When the `Is Trigger` is checked on the knife's main collider so it could slice meat, it stopped colliding with the wall socket and fell to the floor. I solved this issue by keeping the main collider solid and adding a separate `BladeTrigger` child object just to trigger slicing.
* **No separate glass mesh on the oven and microwave:** I realised that both the oven and microwave doors were single meshes, so I couldn't change just the window color. Instead, I placed thin, transparent unlid `Quad` objects slightly in front of each window and toggled them on and off to create the orange glow effects.

---

## 4. Limitations and Reflection

Even though the kitchen has a lot of working features, there are still clear gaps in the project.

The primary limitation in this project is the **oversight of a dedicated VR User Interface (UI)**. Due to time spent debugging physics joints, particle collisions, and appliance scripts, I ran out of time to add canvas menus, settings, or an on-screen guide. Instead, I relied on in-world feedback like glowing appliance windows, the microwave timer, rising steam, and 3D sounds. While this keeps the kitchen feeling immersive, it makes things less clear for a first-time player. If I had more time, I would add a simple wall-mounted recipe board or floating menuj to guide the player.

I also made a few practical shortcuts, such as swappinng prefabs instead of cutting meshes in real time. These choices kept the VR controls comforatble and prevented physics glitches.

Overall, this project taught me alot more about how Unity's XR systems actually work together. Through fixing bugs on colliders, rigidbodies, and XR scripts, I learned how much every setting affects the rest of the scene. It also showed me why planning UI and player guidance early on is just as important as building the mechanics.

---

## 5. Project Setup And Controls

1. Clone the repository and open the project in **Unity** (URP / OpenXR).
2. Open the main kitchen scene under `Assets/Scenes/`.
3. Connect a **Meta Quest** headset (via Link/Air Link or build to APK) and press **Play**.

* **Grip Button:** Grab objects, handles, doors, drawers, and utensils.
* **Index Trigger (while holding):** Ignite lighter, toggle fan remote, pinch food with chopsticks, or eat food near the mouth.
* **Direct Touch / Select:** Operate sink taps, coffee machine, stove knobs, oven dial, and microwave buttons.