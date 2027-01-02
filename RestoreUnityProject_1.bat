@echo off

setlocal EnableExtensions DisableDelayedExpansion

title Unity Git Safe Recovery
echo.
echo ==========================================
echo       UNITY GIT SAFE RECOVERY
echo ==========================================
echo.

where git >nul 2>&1 || (echo ERROR: Git is not installed or not in PATH.& goto :fail)

set "SOURCE="
set /p "SOURCE=Existing local Unity repository folder: "
if not defined SOURCE goto :fail
for %%I in ("%SOURCE%") do set "SOURCE=%%~fI"
if not exist "%SOURCE%\.git" (echo ERROR: Expected a .git folder or file in "%SOURCE%".& goto :fail)
git -C "%SOURCE%" rev-parse --show-toplevel >nul 2>&1 || (echo ERROR: Not a valid repository.& goto :fail)

echo.
echo Current working-copy status (informational only):
git -C "%SOURCE%" status --short

echo.
echo Fetching remote references without changing working files...
git -C "%SOURCE%" fetch origin
if errorlevel 1 (echo ERROR: Fetch failed. Check network and remote configuration.& goto :fail)

echo.
echo Recent commits across all local and fetched branches:
git -C "%SOURCE%" log --all --date=short --pretty=format:"%%h  %%ad  %%d %%s" -30

echo.
echo.
echo Inspect a candidate with: git -C "YOUR_PROJECT" show --stat HASH
echo Choose a commit to test. Repeat this utility with another hash if it fails.

set "HASH="
set /p "HASH=Commit hash to recover (blank to cancel): "
if not defined HASH goto :cancel
echo(%HASH%| findstr /r /i "^[0-9a-f][0-9a-f]*$" >nul || (echo ERROR: Commit must be hexadecimal.& goto :fail)
git -C "%SOURCE%" cat-file -e "%HASH%^{commit}" 2>nul || (echo ERROR: Commit not found.& goto :fail)
for /f "delims=" %%H in ('git -C "%SOURCE%" rev-parse --short=12 "%HASH%^{commit}"') do set "SHORT=%%H"

set "DEST="
set /p "DEST=NEW recovery folder full path (must not exist): "
if not defined DEST goto :cancel
for %%I in ("%DEST%") do set "DEST=%%~fI"
if exist "%DEST%" (echo ERROR: Destination already exists. Nothing overwritten.& goto :fail)
if /i "%DEST%"=="%SOURCE%" (echo ERROR: Destination cannot equal source.& goto :fail)

set "BRANCH=recovery-%SHORT%"
echo.
echo Source: "%SOURCE%"
echo Destination: "%DEST%"
echo Commit: %SHORT%
echo New branch: %BRANCH%
echo No source files or remote branches will be changed unless you choose to push.
choice /c YN /m "Create this separate recovery clone"
if errorlevel 2 goto :cancel

rem Clone local repository, retaining its origin URL when configured.
git clone --no-local "%SOURCE%" "%DEST%"
if errorlevel 1 (echo ERROR: Clone failed. Check destination; a partial folder may remain.& goto :fail)
git -C "%DEST%" switch -c "%BRANCH%" "%HASH%"
if errorlevel 1 (echo ERROR: Could not create recovery branch. Clone remains at destination.& goto :fail)

rem The local clone may have origin pointing at the source folder; use original origin URL for optional push.
for /f "delims=" %%U in ('git -C "%SOURCE%" remote get-url origin 2^>nul') do set "REMOTE_URL=%%U"

if defined REMOTE_URL git -C "%DEST%" remote set-url origin "%REMOTE_URL%"
echo.
echo SUCCESS: Recovered commit %SHORT% in "%DEST%".
echo.
echo Open this folder in Unity Hub and test before pushing.
echo Check ProjectSettings\ProjectVersion.txt for the editor version.
echo.
echo If Git LFS is used, run: git -C "%DEST%" lfs pull
echo.
if not defined REMOTE_URL (echo No origin URL found. Skipping push option.& goto :done)

choice /c YN /m "Push recovery branch to GitHub now (optional)"
if errorlevel 2 goto :done

git -C "%DEST%" push -u origin "%BRANCH%"
if errorlevel 1 (echo WARNING: Push failed; local recovery branch is still available.& goto :done)
echo Recovery branch pushed successfully.


:done
echo.
echo Original project was not modified by checkout, reset, or file replacement.
echo Your original commits remain intact.
pause
exit /b 0


:cancel
echo Cancelled. No recovery requested.
pause
exit /b 0


:fail
echo Recovery not completed.
pause
exit /b 1
