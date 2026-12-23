set project_name=3D_URP_AI_Billiards
set editor_version=2021.3.45f2
set local_directory=C:\Repos\Unity\%editor_version%\%project_name%
set remote_origin=https://github.com/RandallPrice-420/%project_name%

set GIT_TRACE_PACKET=1
set GIT_TRACE=1
set GIT_CURL_VERBOSE=1

git config --global http.postBuffer 524288000
git config --global core.compression 0

set filePath=README.md
pause

git init
git add %filePath%
git commit -m "Initial project upload."
git branch -M master
git remote add origin %remote_origin%
git push -u origin master
git status
pause


git pull origin master
git add .
git commit -m "Extended aiming line to target ball and to bounce off rails."
git push -u origin master
git status
