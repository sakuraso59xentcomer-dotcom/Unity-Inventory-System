# Unity Inventory System

A flexible, scalable inventory and storage system built in Unity using C#. Designed for easy integration into RPGs, survival games, and crafting projects without rewriting existing game logic.

**Demo video:** (вставьте видео или ссылку сюда)

## Key Features

- **Smart Drag-and-Drop:** Smooth item dragging with automatic stacking and swapping. If a target stack is full, any remaining items automatically return to the original slot.
- **Quick Item Transfer:** Instant item movement between containers (e.g., player inventory to chest) using Shift + Left Click. Automatically finds free slots or returns leftover items if the storage is full.
- **Context-Aware Item Dropping:** Press Q to drop a single item or Ctrl + Q to drop the entire stack. Works dynamically: drops the hovered slot when the inventory is open, or the active hotbar slot when closed.
- **Dynamic UI Binding (Shared Storage UI):** No need to create separate UI canvases for every chest or container. A single UI window dynamically loads and displays data from whichever storage object the player interacts with.
- **Slot Filtering & Rules:** Customizable slot restrictions (e.g., hotbar slots accept only usable items, while main inventory slots accept everything).
- **Item Descriptions:** Built-in UI tooltip system to display item details on hover.

## Requirements

- **Unity version:** 6000.9f1 (not tested on others)
- **Packages:** TextMeshPro, NaughtyAttributes

## How to Download

1. Download the repository as a ZIP file.
2. Unpack it and add the project to Unity.
3. Open the preview scene: `Assets/Scenes/Scena`.

## How to Create a New Inventory

1. **Important:** the number of elements in `ItemContainer` must exactly match the number of slots.
2. If you need a slot that prohibits certain items, use a ScriptableObject: in the Project window, right click → Create → Inventory → SlotRule.

## Need It in Your Project?

Need this system integrated into your game? [Order on Fiverr](https://www.fiverr.com/s/emdWRRk)
