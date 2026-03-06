# 🚀 Advanced Gameplay Ability System (UGAS)

**High-Performance | Data-Driven | Tag-Based Framework for Unity RPGs**

---

### 📌 Overview
This is a robust **Gameplay Ability System (GAS)** architecture designed for complex RPG projects. It strictly decouples **Data (Definitions)**, **Logic (Processors)**, and **Effects (Payloads)**, providing a highly modular workflow that scales to hundreds of abilities without creating "Spaghetti Code."

---

### ✨ Key Features (Technical Excellence)

*   **🗄️ Data-Driven Architecture:** Abilities are defined entirely via **ScriptableObjects**. Game Designers can tweak Cooldowns, Mana Costs, and Ranges in the Inspector without touching a single line of code.
*   **⚡ Bitmask Gameplay Tags:** Manages character states (*Stun, Silence, Burning, etc.*) using **Bitwise Operations**. Condition checks are $O(1)$ with **Zero GC Allocation**, ensuring maximum performance for mobile and console.
*   **🧩 Modular Task Pipeline:** Breaks down ability lifecycles into atomic tasks (e.g., `WaitDelay`, `PlayAnimation`, `ApplyEffect`). Built on **Async/Await (UniTask)** for clean, non-blocking sequential logic.
*   **🎯 Interface-Based Targeting:** Flexible targeting logic (*Single, Circle AoE, Cone*) built on an **Interface-driven architecture**, allowing for easy custom search logic integration.
*   **🛠️ Technical Debug Visualizer:** Integrated **Scene View Gizmos** to visualize ability ranges and AoE zones at runtime—perfect for rapid prototyping without 3D assets.

---

### 🏗️ Core Architecture
The system is built on three layers to ensure **Professional Scalability**:

1.  **Ability Specification (Static):** Defines the "DNA" of an ability (Data Container).
2.  **Ability Instance (Runtime):** Manages the execution state, active timers, and stacks for specific actors.
3.  **Effect Interpreter (Processing):** A "Black-Box" engine that calculates complex damage formulas and attribute modifiers.

---

### 💻 Implementation Preview
Triggering an ability from a Player Controller is clean, safe, and efficient:

```csharp
// Example: Casting a Fireball with Tag Validation
public void OnCastInput() 
{
    // The system automatically validates Bitmask Tags (e.g., cannot cast if Stunned)
    if (_abilitySystem.CanActivate(fireballID)) 
    {
        _abilitySystem.TryActivateAbility(fireballID);
    }
}
```

### 📊 Performance & Optimization

*   **Memory Footprint:** Uses **Bit-level compression**. Storing up to **1,000 status effects** costs only **128 bytes of RAM**, significantly reducing the memory overhead compared to traditional list-based approaches.
*   **CPU Optimization:** Engineered for massive battles; the system processes thousands of logic predicates per frame with **zero overhead**, making it ideal for high-density mob encounters or ECS-based projects.
*   **Clean Code Standards:** Strictly follows **SOLID Principles** and proven Design Patterns such as **Command**, **Visitor**, and **Factory** to ensure the codebase is maintainable, testable, and easy to extend.

---

### 📜 Licensing & Commercial Support

This project is licensed under the **GNU GPL v3**.

> [!IMPORTANT]
> **Note for Upwork Clients:** 
> If you require this system for a **Commercial Project** (Steam, Mobile, etc.), need custom integrations (Multiplayer Sync, AI), or want to hire a dedicated Unity Architect, please contact me via my **Upwork Profile** for a **Private Commercial License** and professional consulting.

---

### 🤝 Contact

*   **Developer:** RPG4online(Vy Dong A)
*   **Upwork:** https://www.upwork.com/freelancers/~01c243f601188db7fd
*   **Email:** rpg4online@gmail.com
