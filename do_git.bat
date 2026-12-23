@echo off

rem ----------------------------------------------------------------------------
rem  Configure some git settings.
rem 
rem  Editor versions:
rem    2019.4.41f2
rem    2021.3.45f2
rem    2022.3.62f3
rem    2023.2.22f1
rem    6000.2.51f1
rem    6000.3.1f1
rem    6000.4.2f1
rem 
rem ----------------------------------------------------------------------------
set project_name=3D_URP_AI_Billiards
set editor_version=2021.3.45f2
set local_directory=C:\Repos\Unity\%editor_version%\%project_name%
set remote_origin=https://github.com/RandallPrice-420/%project_name%

rem -----------------------------------------------------------------------------
rem Color codes:
rem   30 = Black   31 = Red     32 = Green
rem   33 = Yellow  34 = Blue    35 = Magenta
rem   36 = Cyan    37 = White
rem   90–97 = Bright colors
rem -----------------------------------------------------------------------------

rem Define ESC variable (ASCII 27)
for /F %%A in ('echo prompt $E ^| cmd') do set "ESC=%%A"

rem Define foreground colors.
set fg_black=%ESC%[30m
set fg_red=%ESC%[31m
set fg_green=%ESC%[32m
set fg_yellow=%ESC%[33m
set fg_blue=%ESC%[34m
set fg_magenta=%ESC%[35m
set fg_cyan=%ESC%[36m
set fg_white=%ESC%[37m

rem Define background colors.
set bg_black=%ESC%[90m
set bg_red=%ESC%[91m
set bg_green=%ESC%[92m
set bg_yellow=%ESC%[93m
set bg_blue=%ESC%[94m
set bg_magenta=%ESC%[95m
set bg_cyan=%ESC%[96m
set bg_white=%ESC%[97m

rem echo %ESC%[30;43mBlack on Yellow%ESC%[0m and %ESC%[37;41mWhite on Red%ESC%[0m
set _white_on_black=%ESC%[37;40m
set _white_on_red=%ESC%[37;41m
set _black_on_yellow=%ESC%[30;43m

echo %fg_cyan%----------------------------------------------------------------------------
echo                                  %_black_on_yellow%IMPORTANT:%_white_on_black%
echo %fg_cyan%----------------------------------------------------------------------------%fg_white%
echo   1.  %fg_green%Close Unity and Visual Studio BEFORE running this batch file.%fg_white%
echo.
echo   2.  %fg_green%Do NOT add a .gitignore or a README.md file in github:%fg_white%
echo       %fg_green%a.  Add the .gitignore file to you Unity project.%fg_white%
echo       %fg_green%b.  The README.md file is created from this batch file.%fg_white%
echo %fg_cyan%----------------------------------------------------------------------------%fg_white%
echo.
set GIT_TRACE_PACKET=1
set GIT_TRACE=1
set GIT_CURL_VERBOSE=1

rem ----------------------------------------------------------------------------
rem  Display the project information.
rem ----------------------------------------------------------------------------
echo project_name.....:  %fg_yellow%%project_name%%fg_white%
echo editor_version...:  %fg_yellow%%editor_version%%fg_white%
echo local_directory..:  %fg_yellow%%local_directory%%fg_white%
echo remote_origin....:  %fg_yellow%%remote_origin%%fg_white%

echo on
git config --global --unset http.proxy
git config --global --unset https.proxy
echo off

rem ----------------------------------------------------------------------------
rem  Check if the remote repository is already created in GitHub.
rem ----------------------------------------------------------------------------
:Check_Repository
echo.
set /p check="%fg_blue%Is the %fg_yellow%%project_name%%fg_blue% repository in GitHub? (%fg_red%Enter%fg_blue%=Y, Y, N)  "
if not defined check ( set "check=y" )
if /I "%check%"=="y" goto Repository_Ready
if /I "%check%"=="n" goto Prompt_Create_Repository
echo %fg_magenta%You must enter %bg_red%Y%fg_magenta% or %bg_red%N%fg_magenta%.%fg_white%
goto Check_Repository

rem ----------------------------------------------------------------------------
rem  Prompt to create the remote repository in GitHub.
rem ----------------------------------------------------------------------------
:Prompt_Create_Repository
echo.
set /p open="%fg_blue%Create the %fg_yellow%%project_name%%fg_blue% repository in GitHub? (%fg_red%Enter%fg_blue%=Y, Y, N)  "
if not defined open ( set "open=y" )
if /I "%open%"=="y" goto Create_Repository
if /I "%open%"=="n" goto No_Repository
echo.
echo %fg_magenta%You must enter %bg_red%Y%fg_magenta% or %bg_red%N%fg_magenta%.%fg_white%
goto Prompt_Create_Repository

rem ----------------------------------------------------------------------------
rem  Create the remote repository in GitHub.
rem   https://github.com/RandallPrice-420?tab=repositories
rem ----------------------------------------------------------------------------
:Create_Repository
echo.
echo Creating %project_name% repository in GitHub...
gh auth login
gh repo create %remote_origin% --public
start msedge %remote_origin%

rem ----------------------------------------------------------------------------
rem  Repository in GitHub, prompt for the step to perform.
rem ----------------------------------------------------------------------------
:Repository_Ready
echo.
set /p step= "%fg_blue%Enter the step to perform (%bg_red%F%fg_blue% = First time, %bg_red%A%fg_blue% = ADD changes and commit, %bg_red%Q%fg_blue% = Quit):  "%fg_white%
rem echo You entered:  %step%
if /I "%step%"=="f" goto First_Time
if /I "%step%"=="a" goto Add_And_Commit
if /I "%step%"=="q" goto Done
echo %fg_magenta%You must enter %bg_red%F%fg_magenta%, %bg_red%A%fg_magenta% or %bg_red%Q%_maghenta%.
goto Repository_Ready

:First_Time
rem ----------------------------------------------------------------------------
rem One-time configuration for this project.
rem
rem  - Configure some github global settings
rem  - Delete the README.md file if it exists
rem  - Create the README.md file
rem  - Initialize the repository
rem  - Add and commit the README.md file
rem  - Refresh the local files from the master branch
rem  - Set the remote origin  
rem  - Push to the remote repository
rem  - Show the status
rem ----------------------------------------------------------------------------
rem echo.
echo %fg_white%
git config --global --add safe.directory %local_directory%
git config --global user.email "randall_price@hotmail.com"
git config --global user.name  "Randall Price"

rem ----------------------------------------------------------------------------
rem  These settings are to resolve the following error:
rem    error: RPC failed; HTTP 408 curl 22 The requested URL returned error: 408
rem    send-pack: unexpected disconnect while reading sideband packet
rem    fatal: the remote end hung up unexpectedly
rem 157286400
rem ----------------------------------------------------------------------------
git config --global http.postBuffer 524288000
git config --global core.compression 0
echo.

set filePath=README.md
if exist %filePath% (
     del %filePath%
    echo %filePath% file deleted.
)
echo ^<h1^>%project_name%^<^/h1^>>> %filePath%
echo.>> %filePath%
echo %project_name% project using Unity %editor_version%.>> %filePath%
echo.>> %filePath%


pause


git init
git add %filePath%
git commit -m "Initial project upload."
git branch -M master
git remote add origin %remote_origin%
git push -u origin master
git status

echo.
echo %bg_green%First time configuration:%fg_white%
echo   %bg_green%- %fg_yellow%%filePath%%bg_green% created and commited.%fg_white%
echo.


:Add_And_Commit
rem ----------------------------------------------------------------------------
rem  - Prompt for the commit message
rem      Example:  Added Part 1 - Spaceship Controls and Part 2 - Bullets.
rem  - Add and commit the changes
rem  - Push to the remote repository
rem ----------------------------------------------------------------------------
rem echo.
echo %fg_white%
set "defaultValue=Initial project upload."
set /p "commit_message=%fg_blue%Enter commit message (%fg_red%Enter%fg_blue% = <%fg_red%%defaultValue%%fg_blue%>, %bg_red%Q%fg_blue% = Quit):  "
if /I "%commit_message%"=="q" goto Done
if not defined commit_message ( set "commit_message=%defaultValue%" )
echo %fg_white%

rem echo %fg_magenta%You entered: %fg_red%%commit_message%%fg_white%
rem pause

echo on
git pull origin master
git add .
git commit -m "%commit_message%"
git push -u origin master
git status
echo off

echo.
echo %bg_green%- Changed files successfully committed and pushed to %bg_blue%%remote_origin%%fg_white%
echo.
pause
exit


rem ----------------------------------------------------------------------------
rem  Repository in GitHub.
rem ----------------------------------------------------------------------------
:No_Repository
echo.
echo %bg_red%- Repository is NOT in GitHub and will NOT be created.%fg_white%
echo.
pause
exit

rem ----------------------------------------------------------------------------
rem  Finished!
rem ----------------------------------------------------------------------------
:Done
echo.
echo Done
pause
exit
