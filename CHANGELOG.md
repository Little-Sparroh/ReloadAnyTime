# Changelog

## 1.1.1
- Refactor

## 1.1.0

- Renamed mod from ReloadAnyTime to AimAnyTime.
- Reworked aiming constraints for cleaner sprint, slide, and reload behavior.
- Soft ADS during reload: keep aim state (FOV) while showing the reload animation.
- Added `Show Reload Anim While Aiming` config option (default on).
- Aim-while-sliding now uses the player-level override (same path as the vanilla upgrade).
- Aim-while-sprinting no longer relies on StopSprint/ResumeSprint hacks.
- Fixed aim-layer priority fighting reload visibility.

## 1.0.1

- Improved config hot-reload when settings change on disk or in-game.

## 1.0.0

- Initial release as ReloadAnyTime.
- Aim while reloading, sliding, and sprinting.
