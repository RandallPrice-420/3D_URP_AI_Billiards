@echo off
setlocal EnableExtensions DisableDelayedExpansion
title Unity Safe Git Recovery
where git >nul 2>&1 || (echo Git is required in PATH.& pause& exit /b 1)
set "SRC="
set /p "SRC=Local Unity Git project folder: "
if not defined SRC exit /b 1
for %%A in ("%SRC%") do set "SRC=%%~fA"
git -C "%SRC%" rev-parse --show-toplevel >nul 2>&1 || (echo Invalid Git repository.& pause& exit /b 1)
set "REC="
:menu
cls
echo UNITY SAFE RECOVERY - Source: %SRC%
echo Recovery: %REC%
echo.
echo 1. Show status and recent commit history
echo 2. Inspect a commit's changes
echo 3. Find last good commit - guided testing
echo 4. Create recovery clone and branch from commit
echo 5. Detect Unity version and launch recovered project
echo 6. Restore Git LFS assets and submodules in recovery
echo 7. Push recovery branch to GitHub
echo 8. Show recovery status
echo 9. Exit
choice /c 123456789 /n /m "Choose: "
if errorlevel 9 exit /b 0
if errorlevel 8 goto status
if errorlevel 7 goto push
if errorlevel 6 goto assets
if errorlevel 5 goto unity
if errorlevel 4 goto recover
if errorlevel 3 goto guided
if errorlevel 2 goto inspect
if errorlevel 1 goto history
:history
echo.
git -C "%SRC%" status --short
echo.
choice /c YN /m "Fetch GitHub history (updates remote refs only)"
if errorlevel 2 goto showlog
git -C "%SRC%" fetch origin || echo Fetch failed; showing locally available history.
:showlog
git -C "%SRC%" log --all --date=short --pretty=format:"%%h  %%ad  %%d %%s" -40
echo.
pause
goto menu
:inspect
set "HASH="
set /p "HASH=Commit hash: "
call :validateHash || goto menu
git -C "%SRC%" show --stat --oneline "%HASH%"
pause
goto menu
:guided
echo.
echo Start with a likely good commit from the history.
echo Use option 4 to make a fresh recovery folder for that commit.
echo Test in Unity. If broken, test an older commit; if good, test a newer one.
echo Narrow the range until the newest known-good commit is identified.
echo This is guided manual testing, not an automated Unity test runner.
echo.
git -C "%SRC%" log --all --oneline -30
pause
goto menu
:recover
set "HASH="
set /p "HASH=Commit hash to test: "
call :validateHash || goto menu
set "DEST="
set /p "DEST=NEW recovery folder (must not exist): "
if not defined DEST goto menu
for %%A in ("%DEST%") do set "DEST=%%~fA"
if exist "%DEST%" (echo Destination exists. Refusing to overwrite.& pause& goto menu)
for /f "delims=" %%A in ('git -C "%SRC%" rev-parse --short=12 "%HASH%^{commit}"') do set "SHORT=%%A"
set "BRANCH=recovery-%SHORT%"
echo.
echo Source: %SRC%
echo New clone: %DEST%
echo New branch: %BRANCH%
choice /c YN /m "Proceed without changing original working files"
if errorlevel 2 goto menu
git clone --no-local "%SRC%" "%DEST%" || (echo Clone failed. Partial destination may remain.& pause& goto menu)
git -C "%DEST%" switch -c "%BRANCH%" "%HASH%" || (echo Branch creation failed.& pause& goto menu)
set "REMOTE="
for /f "delims=" %%A in ('git -C "%SRC%" remote get-url origin 2^>nul') do set "REMOTE=%%A"
if defined REMOTE git -C "%DEST%" remote set-url origin "%REMOTE%"
set "REC=%DEST%"
echo Recovery created. Test this folder in Unity before pushing.
pause
goto menu
:unity
call :needRec || goto menu
set "VERSION="
if exist "%REC%\ProjectSettings\ProjectVersion.txt" for /f "tokens=2" %%A in ('findstr /b /c:"m_EditorVersion:" "%REC%\ProjectSettings\ProjectVersion.txt"') do set "VERSION=%%A"
echo Required Unity version: %VERSION%
set "EDITOR="
if defined VERSION if exist "C:\Program Files\Unity\Hub\Editor\%VERSION%\Editor\Unity.exe" set "EDITOR=C:\Program Files\Unity\Hub\Editor\%VERSION%\Editor\Unity.exe"
if not defined EDITOR if defined VERSION if exist "C:\Program Files\Unity\%VERSION%\Editor\Unity.exe" set "EDITOR=C:\Program Files\Unity\%VERSION%\Editor\Unity.exe"
if not defined EDITOR (
echo Editor not found in standard locations.
set /p "EDITOR=Full path to Unity.exe (blank to skip): "
)
if not defined EDITOR goto menu
if not exist "%EDITOR%" (echo Unity executable not found.& pause& goto menu)
echo Close any other Unity instance using this recovered folder.
choice /c YN /m "Launch recovered project"
if errorlevel 2 goto menu
start "Unity Recovery" "%EDITOR%" -projectPath "%REC%"
goto menu
:assets
call :needRec || goto menu
if exist "%REC%\.gitmodules" (
where git >nul 2>&1
choice /c YN /m "Initialize and update submodules in recovery (may download code)"
if not errorlevel 2 git -C "%REC%" submodule update --init --recursive
)
git lfs version >nul 2>&1
if errorlevel 1 (echo Git LFS unavailable. Install it if your project uses LFS.& pause& goto menu)
choice /c YN /m "Run git lfs pull in recovery"
if not errorlevel 2 git -C "%REC%" lfs pull
pause
goto menu
:push
call :needRec || goto menu
if not defined REMOTE (echo No original origin URL known. Push unavailable.& pause& goto menu)
for /f "delims=" %%A in ('git -C "%REC%" branch --show-current') do set "ACTIVE=%%A"
echo Branch: %ACTIVE%
echo Remote: %REMOTE%
echo Push only after testing the recovered project.
choice /c YN /m "Push this recovery branch to origin"
if errorlevel 2 goto menu
git -C "%REC%" push -u origin "%ACTIVE%"
pause
goto menu
:status
call :needRec || goto menu
git -C "%REC%" status -sb
git -C "%REC%" log -1 --format="%%h %%ad %%s" --date=short
pause
goto menu
:validateHash
if not defined HASH (echo No hash entered.& pause& exit /b 1)
echo(%HASH%| findstr /r /i "^[0-9a-f][0-9a-f]*$" >nul || (echo Hash must contain only hexadecimal characters.& pause& exit /b 1)
git -C "%SRC%" cat-file -e "%HASH%^{commit}" 2>nul || (echo Commit not found locally. Fetch first.& pause& exit /b 1)
exit /b 0
:needRec
if not defined REC (echo Create a recovery clone first using option 4.& pause& exit /b 1)
if not exist "%REC%\.git" (echo Recovery folder unavailable.& pause& exit /b 1)
exit /b 0
