# Cave Monster Hunter

Technical test for Bumi Studio: Game Programmer, Option A (2D Turn-Based Deckbuilder).

## Game Overview

Cave Monster Hunter is a 2D turn-based deckbuilder. You are a miner descending into a mountain to reach its heart, and every action you take is a card played from your hand.

**Goal:** clear three depths in one run. You win by defeating The Burrower at Depth 3. You lose when your HP reaches 0.

**Run flow:** Depth 1 (Cave Bat) → reward → Depth 2 (Stone Golem) → reward → Depth 3 (The Burrower). After each of the first two fights you add 1 of 3 random cards to your deck, or skip. HP carries over between fights and there is no healing. Every run ends with a Mining Report (depth reached, damage dealt, cards added) and a button to start again.

**Battle rules:**

- You have 50 HP. Each turn you get 3 Energy and draw 5 cards. Unplayed cards are discarded at the end of the turn.
- When the draw pile is empty, the discard pile is shuffled into it.
- Block absorbs damage before HP and disappears at the start of its owner's next turn.
- Vulnerable targets take 50% more damage, rounded down. It loses 1 stack after each enemy turn.
- Damage order: base damage → Vulnerable → Block → HP.
- The enemy always shows its next move, with numbers that already include your Vulnerable.

**Controls:** mouse only. Click a card to play it, click End Turn to finish. Hover over cards and stats to read what the terms mean.

## How to Run

1. Open the `Build` folder.
2. Run `Cave Monster Hunter.exe`. Keep all other files in the folder next to it.
3. Press Alt+F4 to quit.

- Engine & version used: Unity 6000.0.75f1, C#, uGUI + TextMeshPro
- Build location: /Build/

To run from source, open the project in Unity 6000.0.75f1, open `Assets/_Project/Scenes/Main.unity` and press Play.

## Technical Decisions

`DeepDelve` in the namespaces is the project's original codename. I kept it because `[SerializeReference]` stores full class names inside the card assets, so a late rename would risk breaking the data.

**Cards are data, effects are behaviour.** `CardData` is a ScriptableObject holding a list of polymorphic `CardEffect` objects through `[SerializeReference]`. Seven small effects combine into all 13 cards. A new card needs no new code, and a new mechanic is one new subclass.

**One resolution path.** Player cards and enemy intents use the same effect classes and the same `EffectResolver`; only the `EffectContext` (source and target) is swapped. Player and enemy also share `Combatant`, so the damage order is written once.

**Rules text comes from the effects.** `GetDescription` builds card and intent text, and its preview uses the same Vulnerable formula as real damage. Tooltips look up known terms in that text, so new cards get them automatically. This depends on English text; localisation would need keyword IDs.

**Deck management has two levels.** `RunManager` owns the permanent deck, HP, depth and statistics. Each battle gets a new `DeckManager` (draw pile, hand, discard pile, Fisher-Yates shuffle) built from that deck. `CardInstance` wraps the shared `CardData`, and ScriptableObjects are never changed at runtime, so a new run only resets `RunManager`.

**Hand-written state machine.** `BattleStateMachine` is plain C# with an enum and explicit transitions: PlayerTurnStart → PlayerTurn → EnemyTurn → Victory or Defeat. The flow is linear and synchronous, so a class per state would add code without benefit.

**Logic does not know the UI.** Logic raises C# events; the UI subscribes and calls commands such as `TryPlayCard` and `EndTurn`. Assembly definitions enforce this: `DeepDelve.UI` references `DeepDelve.Gameplay`, never the reverse.

**Editor tools** (menu `Tools/Deep Delve`, not included in the build):

- *Generate Content* creates the card, enemy and run assets from code, because Unity's default inspector cannot pick a type for `[SerializeReference]` items. Trade-off: regenerating overwrites numbers edited in the inspector.
- *Simulate Run* plays a full run without UI and logs each step.

**Balance.** A temporary heuristic bot (not in this repository) played 5,000 runs per strategy on the real game logic. Cave Bat HP went from 30 to 38, which moved Depth 1 from about 2.1 to 2.9 turns. The bot then won about 69% of runs. This is a bot estimate, not a substitute for playtesting.

**Simplest-option choices:**

- Cards have no target type, because there is only one enemy.
- Boulder Bash does not spend Block.
- There is no hand size limit.
- "Damage dealt" counts HP removed, not damage absorbed by Block.
- The same card can be offered in both rewards.

**Deliberately not done:** map and branching paths, multiple enemies, save system, card upgrades and removal. I kept the scope small to finish the card system properly.

**Use of AI.** This project was designed and developed by me, including the game design, gameplay mechanics, system architecture, and C# implementation.

I used AI as a development assistant to help create editor tools and workflow utilities, including the content generator and run simulator. The AI-assisted tools were used to support development efficiency, while the overall design decisions, gameplay logic, implementation direction, and testing remained under my responsibility.

## What I Would Do With More Time

In priority order:

1. **Game feel.** Attacks currently only change numbers. I would add hit flashes, a small screen shake, floating damage numbers, card play and draw animations, and sound effects for hits, Block and cards. The battle resolves instantly, so this first needs an action queue: the logic records what happened and the UI plays it back step by step, including a readable enemy turn.
2. **UI polish.** Clearer layout and hierarchy, HP bars, consistent fonts and colours, card art and hover feedback. `HandView` destroys and recreates every card on each change; I would reuse card views so cards can animate between piles.
3. **Safer ScriptableObject authoring.** An "Add Effect" dropdown for the inspector, so designers do not need the generator, and validation for empty effect lists, null effects and duplicate IDs. Today a card or intent with no effects throws an error, because its colour or icon is read from the first effect.
4. **Separate stage data.** The background is stored in `EnemyData`, so an enemy cannot be reused in another stage with a different background. A `StageData` asset would hold both.
5. **Automated tests** for the damage order, deck reshuffling and state transitions.
6. **Deeper deckbuilding.** Card removal and upgrades stored per `CardInstance`, and viewers for the deck, draw pile and discard pile.
7. **Quality of life and content.** Quit button, volume setting, save system, then a map with branching paths, rest sites, more statuses and multiple enemies.

## Known Issues

- There is no Quit button; use Alt+F4.
- The enemy turn resolves instantly. The message line and the HP change are the only feedback.
- Tooltips appear at a fixed position and do not follow the mouse.
- Vulnerable ticks down right after the enemy turn, so The Burrower's Tremor (2 stacks) strengthens only its next attack.
- A card or intent with several effects takes its colour or icon from the first effect only. The text always lists every effect.
- The "+" button on an Effects list in the inspector adds an empty entry. Use the content generator instead.

## Credits

- UI card frames and icons: Arena Hero Cards by https://nibstudio.itch.io/ (free; its licence does not allow redistributing the pack itself)
- Character, Backgrounds and enemy art by jojoart
- Music: "swamp-death" by christmaskrumble666, https://freesound.org/people/ChristmasKrumble666/sounds/621070/ (Creative Commons 0)
- Font: Liberation Sans, bundled with TextMesh Pro (SIL Open Font License)