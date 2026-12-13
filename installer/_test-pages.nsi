Unicode true
!define VERSION "0.1.2"

Name "Rizumu test"
OutFile "..\artifacts\installer\_test-pages.exe"
InstallDir "$TEMP\rizumu-test"
RequestExecutionLevel user

Var DesktopShortcut
Var SetDefaultPlayer
Var LaunchApp
Var InstallDone

!include "ui-theme.nsh"

Function ExpButtons
  GetDlgItem $0 $HWNDPARENT 2
  System::Call 'uxtheme::SetWindowTheme(p $0, w "", w "")'
  System::Call 'user32::GetWindowLongW(p $0, i -16) i .r1'
  IntOp $1 $1 | 0x80
  System::Call 'user32::SetWindowLongW(p $0, i -16, i r1)'
  System::Call 'user32::SetWindowTextW(p $0, w "")'
  System::Call 'user32::LoadImageW(p 0, w "$PLUGINSDIR\btn-test.bmp", i 0, i 0, i 0, i 0x10) p .r2'
  SendMessage $0 0xF7 0 $2
FunctionEnd

Page custom WelcomePageShow WelcomePageLeave
Page instfiles "" InstFilesPageShow
Page custom FinishPageShow FinishPageLeave

Function .onInit
  ; EXPERIMENT: undocumented uxtheme ordinal, SetPreferredAppMode(ForceDark)
  System::Call 'uxtheme::135(i 2) i .r0'
  StrCpy $hFooter "0"
  StrCpy $DesktopShortcut "0"
  StrCpy $SetDefaultPlayer "0"
  StrCpy $LaunchApp "0"
  !insertmacro UnpackThemeBitmaps
FunctionEnd



Section
  SetDetailsPrint textonly
  DetailPrint "Тест распаковки..."
  SetDetailsPrint none
  Sleep 2500
  SetDetailsPrint both
  StrCpy $InstallDone "1"
SectionEnd
