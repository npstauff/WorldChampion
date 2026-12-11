# Advanced 2D/2.5D Fighting Game Framework

A high-performance, modular fighting game framework built in Unity, focusing on precision timing, data-driven combat mechanics, and reactive AI. This project was developed with a heavy emphasis on architectural scalability and "frame-perfect" combat logic.

## 🚀 Technical Highlights

### 1. Data-Driven Combat Architecture
The heart of the combat system is built on **ScriptableObjects (`MoveData`, `Moveset`)**. 
- **Decoupled Move Definition:** Every attack is an independent asset containing its own damage, stamina cost, animation clips, and hit-frame timing.
- **Branching Combo Trees:** Combos are not hardcoded; they are defined via `followUpOptions` within the `MoveData` assets, allowing for rapid iteration and complex move-lists without touching code.
- **Runtime Extensibility:** Adding a new character or a new move is as simple as creating a new ScriptableObject and assigning it to a champion's moveset.

### 2. Custom Timing Engine (`ActionTimer.cs`)
To overcome the limitations of standard coroutines and `Update` loops in a high-speed combat environment, I developed a custom **ActionTimer** system.
- **Precision Timing:** Handles hit-frames, recovery, and hit-stun windows with millisecond accuracy.
- **Parallel Execution:** Supports independent timers for sub-actions (e.g., hyper-armor activation starting at 200ms and ending at 500ms within a 1000ms attack).
- **Time-Scale Independence:** Includes "Free" timers that continue to tick during hit-stops or global game pauses, essential for handling UI and camera effects during combat impacts.

### 3. Predictive Risk-Based AI
The AI (`ComputerControllerChampion.cs`) utilizes a **Risk Assessment Model** rather than a simple reactive state machine.
- **Calculated Reactions:** Instead of "cheating" by reading inputs directly, the AI evaluates `attackRisk` vs `defenseRisk` based on the opponent's current "Time Until Hit."
- **Probability-Based Decision Making:** Defense (Parry vs. Dodge vs. Block) is determined by the properties of the incoming move (e.g., undodgeable moves force a parry or guard).

---

## 🛠 Technical Challenges & Solutions

### Challenge: Frame-Perfect Input Buffering
In fighting games, requiring the player to press a button on the *exact* frame an animation ends feels sluggish.
*   **Solution:** Implemented a `bufferWindow` system. If a player inputs a move shortly before the current action completes, the input is stored and executed immediately upon the champion's transition to the `Idle` state. This ensures fluid gameplay while maintaining a high skill ceiling.

### Challenge: Animation-Code Synchronization
Visual animations and logical combat data often fall out of sync when attack speeds are modified.
*   **Solution:** Developed a dynamic `AnimSpeed` scaler. The system calculates the ratio between the animation's natural length and the `timeToComplete` defined in the `MoveData`. It then adjusts the Animator's speed at runtime to ensure the visual hit always aligns with the logical hitbox activation.

### Challenge: Dynamic Side-Switching (Inversion)
Handling character orientation in 2D space is notoriously prone to bugs (inverted inputs, broken hitboxes, wrong-way knockback).
*   **Solution:** A robust `Invert()` system that centralizes character flipping. It ensures that movement vectors, hitbox offsets, and visual sprites are flipped in unison, maintaining consistent logic regardless of whether the player is on the left or right side of the screen.

### Challenge: Visceral Combat Feedback (Hit-stop & VFX)
Standard Unity particle triggers often feel disconnected from the impact of a punch.
*   **Solution:** Created a centralized `VFXManager` that coordinates **Hit-stop** (temporal freezing of characters), camera shakes, and procedural character glows (`PlayerEffectManager`). This provides immediate, satisfying feedback for successful parries, counter-hits, and stance breaks.

---

## 🎨 Design & Gameplay Decisions

*   **Dual Resource Management (Health/Stamina):** Decided to make Stamina as critical as Health. Low stamina doesn't just prevent attacking; it slows movement and increases vulnerability, forcing players to manage their "pacing" rather than just button-mashing.
*   **Precision Defense (Parry/Dodge):** Implemented "Perfect" variants for defensive moves. Reward players for timing their defense within a tight frame window (rewarding with frame advantage or stamina recovery), creating a "High Risk, High Reward" defensive meta.
*   **Feinting (Hard & Soft):** Included feinting to allow for high-level mind games. Hard feints return the player to idle to bait a parry, while soft feints allow "canceling" one move directly into another, enabling deep tactical depth.

---

## 📦 Tech Stack
*   **Engine:** Unity 6000.3.8f1
*   **Input:** New Input System (Event-driven)
*   **Rendering:** Universal Render Pipeline (URP)
*   **Tools:** NaughtyAttributes (Inspector Optimization), LeanTween (Juice & UI)
*   **Architecture:** ScriptableObject Architecture, State Machine Pattern

---

*This project serves as a demonstration of my ability to build complex, scalable game systems that balance high-level architecture with the "feel" and precision required for competitive gameplay.*
