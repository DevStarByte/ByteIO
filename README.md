# ByteIO

![.NET 11](https://img.shields.io/badge/.NET-11-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/language-C%23-239120?style=flat-square)
![Avalonia 12](https://img.shields.io/badge/UI-Avalonia%2012-8B44AC?style=flat-square)
![OpenAL](https://img.shields.io/badge/audio-OpenAL%20%28Silk.NET%29-555555?style=flat-square)
![Platforms](https://img.shields.io/badge/platforms-Linux%20%7C%20Windows%20%7C%20macOS-1677FF?style=flat-square)
![License](https://img.shields.io/badge/license-PolyForm%20Strict%201.0.0-FF3B55?style=flat-square)

A logic-circuit puzzle game: start with a single NAND gate, build your own chips, then build the chips a computer uses to talk to the world: buttons and keyboards, lamps and digit displays, serial lines, I/O ports and interrupts.

Built with C#, .NET 11 and [Avalonia](https://avaloniaui.net).

ByteIO is part of a series with ByteCPU (a 4-bit processor), ByteMemory (latches to RAM and caches) and ByteGPU (pixel shaders). The games share the simulator, the chip format and the save format, so chips made in one work in the others.

## The game

- **Tutorial.** Eleven basics lessons take you from a lone NAND gate to inverters, every two-input gate, adders, a selector and a comparator. Every chip you build is added to your parts, and an on-board coach walks you through the first steps.
- **Memory.** A second tutorial chapter adds a clock and the REG memory part. Build delay lines, toggles, registers and counters. Clocked tests are shown as a timing diagram, tick by tick.
- **Input.** Turn buttons into clean signals: an edge detector that catches the moment of a press, a debouncer for chattering contacts, a priority key encoder, and a scanner for a 4×2 keyboard matrix.
- **Output.** Drive what the user sees: an LED dimmer using pulse-width modulation, a 7-segment decoder for the digits 0 to 9, and a display controller that multiplexes two digits over one set of segment wires.
- **Serial.** Send numbers down a single wire: a parity bit, a shift register, a parallel-to-serial converter, then a UART transmitter and receiver with start and stop bits.
- **Ports and interrupts.** How a processor reaches its devices: an address decoder (the same DEC2 as in ByteMemory), an output port that latches what the processor writes, an interrupt flag (and why interrupts beat polling), and a two-device interrupt controller with masks and a vector.
- **Kestrel Kiosks.** A storyline that starts once you know your inputs: a two-person startup building ticket kiosks for train stations hires you for the keypad, a debounced digit key, the price display, a receipt printer with a parity bit, a card reader that raises an interrupt, and finally the kiosk's I/O board that connects their processor to all of it.
- **Bitsy Robotics.** A second storyline, shared with ByteCPU: a garage startup's parcel robot, from bumpers and line following to brakes, bump memory and a parcel counter.
- **Contracts.** After the tutorial, clients post jobs on a contract board: fridge door logic, an espresso machine interlock, garage door safety, a bank vault, and once you've built the I/O chips, a Caps Lock lamp, a volume knob direction decoder, a scoreboard digit, a baud divider and a barcode check. Offers are drawn at random from what your rank allows.
- **Company money.** Your company starts with 100 cr. Clients pay the fee as soon as you accept a job, and the parts you build with are paid when you deliver, so cheaper builds keep more. There are no budgets: any working build is accepted. Give a job back unfinished and you repay the fee. Rebuild a delivered job more cheaply to raise your best profit, which counts toward your rank.
- **Chip workshop.** Design your own parts: name a chip, choose its pins, build what's inside and save it. Custom chips appear in your parts bar for contracts and the sandbox, cost what their insides cost, can be built from other custom chips, and can hold up to 6 bits of memory.
- **Buses.** In the chip workshop and the sandbox, a pin can carry 4 bits at once: write `A:4` when you name a chip's pins. A bus is one thick wire showing its value; SPLIT4 and JOIN4 turn it into wires and back, and HIGH gives a steady 1. Chips with bus pins work the same in ByteCPU.
- **Look inside.** Double-click any part to open the board it was built from: your lesson or contract build, your own chip, or a NAND flip-flop for REG. Next to it are your results for that build: its truth table or timing diagram, how many parts you used and whether it was NAND only.
- **Debugger.** In the sandbox and the chip workshop, press Debug (or F10) to step through your circuit: the signal moves one layer of parts per step, parts it hasn't reached yet are greyed out, and the ones it just reached are outlined. On boards with memory, stepping past the end ticks the clock. Run all inputs plays every input combination through the board like a test run, fills in the truth table row by row and sums up what each output did, with no pass or fail.
- **Achievements.** 35 local achievements for progress, frugal or clever builds and using the tools, a couple of them secret.
- **Ranks.** Profits raise your rank from Apprentice to Chip architect, and higher ranks unlock bigger clients.
- **Your company.** When the contract board opens you found your own company: clients hire it by name, and you can rename it in Settings.
- **English and German.** Every lesson, guide and contract is in both languages.

Test results only appear once you run the tests. The run plays every input combination through your board while signals flow along the wires.

## Install

Download the latest version from [Releases](https://github.com/DevStarByte/ByteIO/releases/latest):

| System | File |
| --- | --- |
| Windows | `ByteIO-win-x64-Setup.exe` |
| macOS (Apple Silicon) | `ByteIO-osx-arm64-Setup.pkg` |
| macOS (Intel) | `ByteIO-osx-x64-Setup.pkg` |
| Linux | `ByteIO-linux-x64.AppImage` |

### Arch Linux

ByteIO is in the signed `[devstarbyte]` pacman repo. Add it to `/etc/pacman.conf`:

```ini
[devstarbyte]
SigLevel = Required
Server = https://raw.githubusercontent.com/DevStarByte/arch-repo/master/$arch
```

trust its signing key once:

```sh
curl -sL https://raw.githubusercontent.com/DevStarByte/arch-repo/master/devstarbyte.asc | sudo pacman-key --add -
sudo pacman-key --lsign-key 2F59DCCF36A08B6C4BB5556DF8E225736ED216F0
```

then install it (or `byteio-beta` for pre-releases):

```sh
sudo pacman -Sy byteio
```

pacman keeps it up to date with `sudo pacman -Syu`.

### Updates

Installed copies update themselves: new versions download in the background and install when you choose **Restart to update** on the main menu. You can turn this off in Settings.

The installers aren't code-signed yet. On macOS, right-click the installer and choose **Open** the first time; on Windows, choose **More info → Run anyway** if SmartScreen warns you.

## Build and run

You need the [.NET 11 SDK](https://dotnet.microsoft.com/download).

```sh
dotnet run
```

Progress is saved to your local app data folder (`~/.local/share/ByteIO/save.json` on Linux).

### Checks

```sh
dotnet run --project Tests/Checks
```

Wires a reference solution for every lesson and contract, using only the parts the player has at that point, and runs it through the game's own simulator and tests. It also checks that every lesson has a guide and that every text has a German translation. Exit code 0 when everything passes.

## Controls

| Input | Action |
| --- | --- |
| Drag from pin to pin | Connect a wire |
| Ctrl + drop on a pin | Connect and keep the wire for more pins |
| Click an input | Flip it between 0 and 1, or count a bus input up (Ctrl + click counts down) |
| Right-click | Remove a part or wire |
| Drag empty space | Select parts (Shift adds to the selection) |
| Right-drag | Pan the board |
| Ctrl + Z / Ctrl + Shift + Z | Undo / redo |
| Ctrl + C / X / V | Copy, cut and paste parts |
| Ctrl + D | Duplicate the selection |
| Delete | Remove the selected parts |
| C over a wire | Cycle the wire's color (all wires from that output change together) |
| C over a part | Cycle the part's color (over a selected part, every selected part changes together) |
| Share / import buttons | Copy the board as a code, or import a code from the clipboard |
| Pencil button / double-click a note | Add a note to the board / edit it |
| Shift + click | Place several of the same part |
| Scroll / Home | Zoom / fit the board to the view |
| Esc | Pause menu |
| F1 | Show the controls in-game (also in the pause and title menus) |
| F11 | Fullscreen |

## License

Copyright (c) 2026 DevStarByte

ByteIO is source-available under the [PolyForm Strict License 1.0.0](LICENSE.md): you may use it for noncommercial purposes, but not distribute it, modify it or build on it.

Bundled fonts, icons and libraries keep their own licenses. See [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
