# The Convenience Store on a Snowy Night (雪の夜のコンビニ)

![The Convenience Store on a Snowy Night: a Japanese escape game for iPhone and iPad, with eight stories and a new puzzle every day](docs/banner.jpg)

A story-driven escape game for iPhone and iPad, made with Unity 6 and C#.
You explore a small snowbound town, search its rooms for clues, and solve puzzles to open each door.

**Status:** version 1.0.0 was submitted to the App Store in December 2026 and is waiting for review.
**Language:** the game is in Japanese. The captions below are in English to show what each part does.

<p>
<img src="docs/01_store.jpg" width="24%" alt="Locked in on the store's last night: inside the convenience store">
<img src="docs/02_town.jpg" width="24%" alt="One small town, eight stories: the snowy town that serves as the home screen">
<img src="docs/03_rooms.jpg" width="24%" alt="Every room is a new world: a sleeper train, a cafe, an inn and a summer festival">
<img src="docs/04_clues.jpg" width="24%" alt="Find the clues, solve the puzzle: a close-up of the drinks fridge">
</p>
<p>
<img src="docs/05_daily.jpg" width="24%" alt="A new puzzle every day: put the goods in the order the clues describe">
<img src="docs/06_weekly.jpg" width="24%" alt="A room that changes every Monday: the weekly workshop">
<img src="docs/07_story.jpg" width="24%" alt="Warm stories, a little bittersweet: the planetarium">
<img src="docs/08_hint.jpg" width="24%" alt="Three levels of hints, so nobody gets stuck: the hint window">
</p>

## Features

- **Eight stories**, each with its own rooms, items, puzzles and ending
- **A daily puzzle**, with a different puzzle type for each day of the week
- **A weekly room** whose clues and answers change every Monday
- **Three-level hints**, so beginners can always finish
- **Works offline**, with progress saved automatically on the device

## How it is built

**Rules are separate from graphics.** The puzzle rules (`GameState.cs`, `StoreState.cs`, `Tale.cs`) contain no drawing code, so they can be played automatically by tests.

**The daily and weekly puzzles need no server.** They are generated from the date, so every player gets the same puzzle on the same day without an internet connection.

**Tests play the game.** The tools in `Assets/Editor` check that:

- thousands of random play orders never leave the player stuck
- following the hints always finishes a story
- two years of daily puzzles can all be solved
- in ten years of weekly rooms, the clues always lead to exactly one answer

**Ads never block the player.** If the player is offline or no ad is available, hints open for free.

| Part | Files in `Assets/Scripts` |
|---|---|
| Town and home screen | `Town.cs`, `TownState.cs`, `Home.cs` |
| Stories | `Tales.cs`, `Tale.cs`, `TaleView.cs` |
| Photo studio and store | `Game.cs`, `GameState.cs`, `Store.cs`, `StoreState.cs` |
| Daily puzzles | `Daily.cs`, `DayRoom.cs` |
| Weekly room | `Weekly.cs`, `WeekView.cs` |
| Sounds, generated in code | `Sfx.cs` |
| Ads | `Ads.cs`, `AdMob.cs` |

## Run it

1. Install Unity **6000.3.10f1**. Add **iOS Build Support** to build for iPhone.
2. Clone this repository and open the folder in Unity Hub.
3. Open `Assets/Scenes/SampleScene.unity` and press Play.

The tests are in Unity's **Sakura** menu. To make the Xcode project, use **Sakura > Export for iPhone** (see [HOW_TO_EXPORT.txt](HOW_TO_EXPORT.txt)).

If you build your own copy, replace the AdMob IDs in `Assets/Scripts/AdMob.cs` and in the Google Mobile Ads settings.

## Links

[Support](https://omar-abidi-dev.github.io/yukinoyoru/) · [Privacy policy](https://omar-abidi-dev.github.io/yukinoyoru/privacy.html)

## Copyright

© 2026 Omar Abidi. All rights reserved. The code is shown here for viewing only; please do not reuse the code, artwork or story without permission.
Third-party packages in `Packages` keep their own licenses.
