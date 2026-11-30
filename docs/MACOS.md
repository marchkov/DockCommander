# DockCommander on macOS

This is an experimental Apple Silicon build of DockCommander 0.3.0-alpha.3. It is not a stable
release. Intel Macs are not supported. Windows and Linux remain the platforms exercised by the
release gate.

## Install

The disk image is `DockCommander-macos-arm64.dmg`. It contains `DockCommander.app` and a shortcut
to Applications. Drag the app to Applications, or run it from the image.

The app is self-contained. A separate .NET install is not required. The runtime bundled in the app
is .NET 10 for `osx-arm64`. The build is not trimmed and is not Native AOT.

The bundle identifier is `cz.marchkov.dockcommander`. The app is ad-hoc signed. It is not signed
with a Developer ID and it is not notarized.

Gatekeeper will warn on first launch. Do not turn Gatekeeper off, and do not remove the quarantine
flag for the whole disk. Use the exception macOS offers for this copy:

- On current macOS: System Settings → Privacy & Security → Open Anyway.
- Or right-click `DockCommander.app`, choose Open, then choose Open again.

## Files

Create, rename, copy, move and delete work on local disks. `/tmp`, `/var` and `/etc` are accepted
only when those symbolic links point at `/private/tmp`, `/private/var` and `/private/etc`. The check
reads the link target. It does not trust the prefix, and it does not follow any other symbolic link.
A link or junction anywhere else in the path is still refused. The check and the later filesystem
call are separate, so this does not close a race where a link changes in between.

File names follow the volume. `pathconf` (`_PC_CASE_SENSITIVE`) is read for the mount that contains
the path, so an external disk can differ from the boot volume. The bytes of a name are not rewritten.
A rename that changes only letter case is kept. If the volume cannot be identified, DockCommander
treats a name collision as case-insensitive and still asks the filesystem whether the destination
exists before replacing it.

F8 moves local files and directories to the Trash with `NSFileManager.trashItemAtURL`. It is not a
rename into `~/.Trash`, and a Trash failure is not turned into a permanent delete. Shift+F8 deletes
permanently after the usual confirmation. A remote connection has no Trash and still asks before a
permanent delete.

The location buttons are Home, the filesystem root, and volumes mounted under `/Volumes`. A volume
that is unavailable is skipped. The boot volume is not listed twice when its device id matches `/`.
Newly mounted or removed volumes refresh the location row and Alt+F1 without restarting the app.

## Connections

Saved passwords and keys are encrypted with a local key file, not the macOS Keychain. The key file
is mode `0600` and its directory is mode `0700`. If those permissions cannot be set, the password is
not saved. Windows builds still use DPAPI. A secret saved on one operating system does not open on
another.

## Keyboard

```text
Tab       Switch active pane
Alt+F1    Choose location in active pane
Alt+F2    Toggle Local / Remote
```

Alt is Option. On a laptop keyboard the function keys may need Fn or the “Use F1, F2, etc. as
standard function keys” setting.

Commander shortcuts stay on Ctrl. Command is not a global replacement for Ctrl.

| Action | Ctrl shortcut | Command alias |
| --- | --- | --- |
| Find Files | Ctrl+F / Alt+F7 | Command+F |
| Find in text editor | Ctrl+F | Command+F |
| Save in text editor | Ctrl+S | Command+S |

Ctrl+Space, Space, F3–F8, Alt+F1, Alt+F2 and Alt+F7 are unchanged. There is no Finder context menu.

Find Files: type part of a name (for example `report`) for a substring match, or use `*` / `?`
wildcards. `;` separates masks.

## Window

macOS uses the system traffic-light close, minimize and zoom buttons on the left. Light and dark
themes still apply to the application content. Windows and Linux keep the custom caption bar.

## Drag and drop

Pane-to-pane drag is supported. Starting a drag from DockCommander builds a native pasteboard that
always includes a system format (local file items when available, otherwise the entry names as
text). The previous Alpha 2 abort when beginning a drag from a pane is addressed in packaging of
the payload; interactive Finder ↔ DockCommander verification is still required on a real Mac.

## Report a problem

Use non-critical files for the first copy, move, Trash and delete tests. Include the macOS version,
whether the disk is the internal volume or an external one, and what you expected. Issues belong on
the [GitHub repository](https://github.com/marchkov/DockCommander/issues).

## Tester checklist (Alpha 3)

Use disposable files for move, Trash and delete.

- Connect a USB drive while DockCommander is running.
- Confirm that it appears in the location buttons and in Alt+F1.
- Disconnect the USB drive and confirm it disappears from those lists.
- Drag files and directories between DockCommander panes.
- Drag files and directories from DockCommander to Finder.
- Drag files and directories from Finder to DockCommander.
- Cancel a drag operation (Esc or drop outside a target).
- Switch between Local and Remote with Alt+F2 on each pane.
- Switch between panes using Tab, then navigate with Up/Down.
- Navigate saved connections with Up/Down after Tab (both panes Remote).
- Search for a file using only part of its name.
- Search using explicit wildcard masks such as `*.pdf`.
- Test Command+F (Find Files and editor find) and Command+S (editor save).
- Confirm native traffic-light window controls on the left.
- Switch light and dark themes.
- Note any freeze, crash, or result you did not expect.
