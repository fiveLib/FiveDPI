#!/bin/bash
# Tests for install.sh, uninstall.sh and `make dist`. Temporary directories only: nothing under the real
# ~/Applications, ~/Library or network settings is touched, and no app is started.
set -u
HERE=$(cd "$(dirname "$0")" && pwd)
MAC=$HERE/..
ROOT=$(mktemp -d "${TMPDIR:-/tmp}/fivedpi-installtest.XXXXXX") || exit 1
. "$(cd "$(dirname "$0")" && pwd)/isolate.sh"; iso_init
PASSED=0 FAILED=0
trap 'rm -rf "$ROOT"' EXIT

ok() { PASSED=$((PASSED + 1)); echo "ok   - $1"; }
bad() { FAILED=$((FAILED + 1)); echo "FAIL - $1"; }
check() { if eval "$2"; then ok "$1"; else bad "$1"; fi; }

# A fake app bundle: marker file $2 inside, and a fivedpi script that logs "restore" to $LOG.
make_app() {
  mkdir -p "$1/FiveDPI.app/Contents/MacOS" "$1/FiveDPI.app/Contents/Resources"
  echo "$2" > "$1/FiveDPI.app/Contents/MacOS/FiveDPI"
  printf '#!/bin/bash\necho "$1 STATE_DIR=$STATE_DIR" >> "$LOG"\nrm -f "$STATE_DIR/state"\n' > "$1/FiveDPI.app/Contents/Resources/fivedpi"
  chmod +x "$1/FiveDPI.app/Contents/Resources/fivedpi"
}
# Fake pgrep: "running" if the file named by $RUNNING exists.
printf '#!/bin/bash\n[ -f "$RUNNING" ]\n' > "$ROOT/pgrep"; chmod +x "$ROOT/pgrep"
export FIVEDPI_PGREP=$ROOT/pgrep RUNNING=$ROOT/running LOG=$ROOT/log

# (i) install from an app next to the script
R=$ROOT/rel; mkdir -p "$R"; cp "$MAC/install.sh" "$R/"; make_app "$R" v1
INST=$ROOT/Applications/sub; export FIVEDPI_INSTALL_DIR=$INST
xattr -w com.apple.quarantine "0081;00000000;Test;" "$R/FiveDPI.app" 2>/dev/null
out=$(bash "$R/install.sh" 2>&1); rc=$?
check "install: exits 0 and creates the install dir" '[ $rc = 0 ] && [ -d "$INST/FiveDPI.app" ]'
check "install: app content copied" '[ "$(cat "$INST/FiveDPI.app/Contents/MacOS/FiveDPI")" = v1 ]'
check "install: quarantine attribute removed from the copy" '! xattr "$INST/FiveDPI.app" | grep -q quarantine'
# Never let a later step execute a quarantined file (Gatekeeper would pop a dialog): strip the flag test-side now.
xattr -dr com.apple.quarantine "$INST/FiveDPI.app" "$R/FiveDPI.app" 2>/dev/null
check "install: source app left alone" '[ -d "$R/FiveDPI.app" ]'
check "install: no temp copy left behind" '[ "$(ls -A "$INST")" = FiveDPI.app ]'
check "install: prints next steps, does not open" 'echo "$out" | grep -q "menu bar"'

# (ii) reinstall replaces
echo v2 > "$R/FiveDPI.app/Contents/MacOS/FiveDPI"; touch "$INST/FiveDPI.app/old-file"
bash "$R/install.sh" >/dev/null 2>&1; rc=$?
check "reinstall: content replaced, old files gone" '[ $rc = 0 ] && [ "$(cat "$INST/FiveDPI.app/Contents/MacOS/FiveDPI")" = v2 ] && [ ! -e "$INST/FiveDPI.app/old-file" ]'

# (iii) refuses while running
echo v3 > "$R/FiveDPI.app/Contents/MacOS/FiveDPI"; touch "$RUNNING"
out=$(bash "$R/install.sh" 2>&1); rc=$?
check "running: install refuses with a quit message, app untouched" '[ $rc != 0 ] && echo "$out" | grep -q "quit FiveDPI" && [ "$(cat "$INST/FiveDPI.app/Contents/MacOS/FiveDPI")" = v2 ]'
rm -f "$RUNNING"

# (iv) bad option
bash "$R/install.sh" --bogus >/dev/null 2>&1; rc=$?
check "install: unknown option fails" '[ $rc = 2 ]'

# (v) uninstall deletes only the expected files and the bundle
export FIVEDPI_LAUNCH_AGENTS_DIR=$ROOT/LA STATE_DIR=$ROOT/AS/FiveDPI FIVEDPI_APP_LOG=$ROOT/Logs/FiveDPI/fivedpi.log
mkdir -p "$ROOT/LA" "$STATE_DIR/config" "$ROOT/Logs/FiveDPI"
touch "$ROOT/LA/org.fivedpi.menubar.plist" "$ROOT/LA/other.plist" "$STATE_DIR/config/config" "$STATE_DIR/config/sites.txt" \
  "$STATE_DIR/config/apps.txt" "$STATE_DIR/state" "$STATE_DIR/app.lock" "$ROOT/Logs/FiveDPI/fivedpi.log"
touch "$STATE_DIR/config/mine.txt" "$ROOT/Logs/FiveDPI/other.log"
: > "$LOG"; cp "$MAC/uninstall.sh" "$ROOT/uninstall.sh"
printf 'n\n' | bash "$ROOT/uninstall.sh" >/dev/null 2>&1; rc=$?
check "uninstall: answering no cancels and deletes nothing" '[ $rc != 0 ] && [ -d "$INST/FiveDPI.app" ] && [ -f "$STATE_DIR/state" ]'
printf 'y\n' | bash "$ROOT/uninstall.sh" >/dev/null 2>&1; rc=$?
check "uninstall: exits 0, bundle gone" '[ $rc = 0 ] && [ ! -e "$INST/FiveDPI.app" ]'
check "uninstall: restore ran once with the state dir" '[ "$(cat "$LOG")" = "restore STATE_DIR=$STATE_DIR" ]'
check "uninstall: LaunchAgent, config files, state, lock and log removed" '[ ! -e "$ROOT/LA/org.fivedpi.menubar.plist" ] && [ ! -e "$STATE_DIR/config/config" ] && [ ! -e "$STATE_DIR/config/sites.txt" ] && [ ! -e "$STATE_DIR/config/apps.txt" ] && [ ! -e "$STATE_DIR/state" ] && [ ! -e "$STATE_DIR/app.lock" ] && [ ! -e "$ROOT/Logs/FiveDPI/fivedpi.log" ]'
check "uninstall: unrelated files and folders that are not empty survive" '[ -f "$ROOT/LA/other.plist" ] && [ -f "$STATE_DIR/config/mine.txt" ] && [ -f "$ROOT/Logs/FiveDPI/other.log" ]'

# (vi) without a saved state: no restore; empty folders are removed
make_app "$INST" v4
rm -rf "$ROOT/AS" "$ROOT/Logs"; mkdir -p "$STATE_DIR/config" "$ROOT/Logs/FiveDPI"; touch "$STATE_DIR/config/config"; : > "$LOG"
bash "$ROOT/uninstall.sh" --yes >/dev/null 2>&1; rc=$?
check "uninstall --yes: no restore without a state file, empty folders removed" '[ $rc = 0 ] && [ ! -s "$LOG" ] && [ ! -e "$STATE_DIR" ] && [ ! -e "$ROOT/Logs/FiveDPI" ] && [ ! -e "$INST/FiveDPI.app" ]'

# (vii) refuses while running, and refuses a path that is not FiveDPI.app
make_app "$INST" v5; touch "$RUNNING"
bash "$ROOT/uninstall.sh" --yes >/dev/null 2>&1; rc=$?
check "uninstall: refuses while running" '[ $rc != 0 ] && [ -d "$INST/FiveDPI.app" ]'
rm -f "$RUNNING"
mkdir -p "$ROOT/Precious"; touch "$ROOT/Precious/file"
FIVEDPI_APP_PATH=$ROOT/Precious bash "$ROOT/uninstall.sh" --yes >/dev/null 2>&1; rc=$?
check "uninstall: refuses a path not ending in /FiveDPI.app" '[ $rc != 0 ] && [ -f "$ROOT/Precious/file" ]'

# (viii) make dist: the zip holds the app and both scripts under FiveDPI-macos/
make -C "$MAC" dist >"$ROOT/dist.log" 2>&1; rc=$?
ZIP=$MAC/build/FiveDPI-macos.zip
check "dist: make dist succeeds and writes the zip" '[ $rc = 0 ] && [ -f "$ZIP" ]'
LIST=$(unzip -Z1 "$ZIP" 2>/dev/null)
check "dist: zip has FiveDPI-macos/install.sh, uninstall.sh and FiveDPI.app" 'echo "$LIST" | grep -qx "FiveDPI-macos/install.sh" && echo "$LIST" | grep -qx "FiveDPI-macos/uninstall.sh" && echo "$LIST" | grep -q "^FiveDPI-macos/FiveDPI.app/Contents/MacOS/FiveDPI\$"'
check "dist: no AppleDouble (._) entries" '! echo "$LIST" | grep -q "\(^\|/\)\._"'
check "dist: nothing outside FiveDPI-macos/ (no __MACOSX)" '! echo "$LIST" | grep -v "^FiveDPI-macos/" | grep -q .'
check "dist: scripts in the zip are executable" 'unzip -Zv "$ZIP" FiveDPI-macos/install.sh 2>/dev/null | grep -q "Unix file attributes.*755"'

iso_guard_end
echo "$PASSED passed, $FAILED failed"
[ $FAILED -eq 0 ]
