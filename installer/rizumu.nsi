; Rizumu - Windows installer (NSIS 3)
;
; The player is a self contained .NET build plus a native GTK4 runtime, so the
; installer copies a folder, creates shortcuts and registers the file type.
;
; Two builds come out of this script:
;   THEMED=1  the player's own look - dark palette, accent colour, artwork
;   THEMED=0  stock NSIS pages, same payload
;
; Both share one payload and one compression setting, so the only difference is
; the user interface.
;
; Build with build/make-installer-win.sh, which publishes the app, bundles GTK
; and calls makensis with the defines below.

Unicode true
ManifestDPIAware true
ManifestSupportedOS all

!include "nsDialogs.nsh"
!include "LogicLib.nsh"
!include "FileFunc.nsh"
!include "WinVer.nsh"

; ---------------------------------------------------------------- parameters

!ifndef VERSION
  !define VERSION "0.1.2"
!endif

!ifndef BUNDLE_DIR
  !define BUNDLE_DIR "..\artifacts\installer\rizumu-win-x64"
!endif

!ifndef OUT_DIR
  !define OUT_DIR "..\artifacts\installer"
!endif

; 1 = the player's dark look, 0 = plain NSIS pages.
!ifndef THEMED
  !define THEMED 1
!endif

; zlib        - decompresses at several hundred MB/s, bigger file
; lzma        - smaller file, one sequential decode pass, noticeably slower
; The build script passes this in so both can be measured on the same payload.
!ifndef COMPRESS
  !define COMPRESS "zlib"
!endif

!ifndef DICT_SIZE
  !define DICT_SIZE 32
!endif

!ifndef SUFFIX
  !define SUFFIX ""
!endif

; Installed size in KB, filled in by the build script (see EstimatedSize).
!ifndef APP_SIZE_KB
  !define APP_SIZE_KB 230000
!endif

!define APP_NAME "Rizumu"
!define APP_EXE "rizumu.exe"
!define APP_PUBLISHER "Lahanig"
!define APP_REG_NAME "Rizumu"
!define APP_DESC "A lightweight, modern music player built with C#, GTK4 and raylib"

; ------------------------------------------------------------------ metadata

Name "${APP_NAME} ${VERSION}"
BrandingText "${APP_NAME} ${VERSION}"

; Without these the setup and uninstaller carry the stock NSIS icon - both in
; Explorer and in the little header bitmap the install page draws.
Icon "rizumu.ico"
UninstallIcon "rizumu.ico"

OutFile "${OUT_DIR}\Rizumu-${VERSION}-win-x64-setup${SUFFIX}.exe"

; Per user by default: no UAC prompt, and the file association belongs to the
; user anyway.
InstallDir "$LOCALAPPDATA\Programs\${APP_NAME}"
; InstallDirRegKey is deliberately not used: it is applied after the command
; line is parsed, so a silent "setup.exe /S /D=..." silently landed in the
; default folder. The previous location is read in .onInit instead, which can
; tell whether /D was given.

RequestExecutionLevel user

!if "${COMPRESS}" == "lzma"
  SetCompressor /SOLID lzma
  SetCompressorDictSize ${DICT_SIZE}
!else
  SetCompressor zlib
!endif

; XPStyle is deliberately left off: it forces the classic wizard look and the
; window then ignores DwmSetWindowAttribute, so the dark caption never appears.
CRCCheck on

VIProductVersion "${VERSION}.0"
VIAddVersionKey "ProductName" "${APP_NAME}"
VIAddVersionKey "ProductVersion" "${VERSION}"
VIAddVersionKey "FileVersion" "${VERSION}"
VIAddVersionKey "CompanyName" "${APP_PUBLISHER}"
VIAddVersionKey "FileDescription" "${APP_NAME} music player setup"
VIAddVersionKey "LegalCopyright" "MIT"

; ------------------------------------------------------------------ variables

Var DesktopShortcut
Var SetDefaultPlayer
Var LaunchApp
Var InstallDone

; --------------------------------------------------------------- page layout

!if ${THEMED}
  ; The themed build uses bare NSIS pages rather than MUI. MUI patches the
  ; shared page template with a header strip of its own, which showed up as a
  ; white band above the artwork no matter what the page painted.
  !include "ui-theme.nsh"

  Page custom WelcomePageShow WelcomePageLeave
  Page instfiles "" InstFilesPageShow
  Page custom FinishPageShow FinishPageLeave

  UninstPage uninstConfirm
  UninstPage instfiles
!else
  !include "MUI2.nsh"

  !define MUI_ICON "rizumu.ico"
  !define MUI_UNICON "rizumu.ico"
  !define MUI_ABORTWARNING

  !insertmacro MUI_PAGE_WELCOME
  !insertmacro MUI_PAGE_DIRECTORY
  !insertmacro MUI_PAGE_INSTFILES

  ; The launch happens on the click that leaves the finish page, not in
  ; .onGUIEnd: an Exec issued there did not reliably survive the installer's own
  ; shutdown, and the player only appeared on roughly every other run.
  !define MUI_PAGE_CUSTOMFUNCTION_LEAVE FinishLeavePlain
  !insertmacro MUI_PAGE_FINISH

  !insertmacro MUI_UNPAGE_CONFIRM
  !insertmacro MUI_UNPAGE_INSTFILES

  !insertmacro MUI_LANGUAGE "Russian"
  !insertmacro MUI_LANGUAGE "English"
!endif

; ------------------------------------------------------------------- helpers

!if ${THEMED}
; Runs once, after the wizard window exists and before the first page.
Function .onGUIInit
  ; Windows draws a light caption and a light frame around the wizard, which sat
  ; badly over the player's dark pages. Immersive dark mode turns both dark;
  ; 20 is the current attribute, 19 the one older Windows 10 builds understand.
  ; Immersive dark mode (20, and 19 on older Windows 10 builds) still leaves
  ; the caption a shade of grey, so on Windows 11 the exact colours are set
  ; as well: caption #222226, text white, border #3c3c46.
  System::Call 'dwmapi::DwmSetWindowAttribute(p $HWNDPARENT, i 20, *i 1, i 4)'
  System::Call 'dwmapi::DwmSetWindowAttribute(p $HWNDPARENT, i 19, *i 1, i 4)'
  System::Call 'dwmapi::DwmSetWindowAttribute(p $HWNDPARENT, i 35, *i ${REF_WINDOW}, i 4)'
  System::Call 'dwmapi::DwmSetWindowAttribute(p $HWNDPARENT, i 36, *i ${REF_TEXT}, i 4)'
  System::Call 'dwmapi::DwmSetWindowAttribute(p $HWNDPARENT, i 34, *i ${REF_BORDER}, i 4)'
  System::Call 'user32::SetWindowPos(p $HWNDPARENT, p 0, i 0, i 0, i 0, i 0, i 0x37)'

  ; The install page is the stock NSIS one and offers no hook into its painting,
  ; so the dialog class is given a dark erase brush instead. The custom pages
  ; cover themselves with artwork, so the brush only ever shows there.
  System::Call 'gdi32::CreateSolidBrush(i ${REF_WINDOW}) p .r1'
  System::Call 'user32::SetClassLongPtrW(p $HWNDPARENT, i -10, p r1)'
FunctionEnd
!endif

; Explorer keeps showing the old icon and handler until it is told that the
; association changed.
!macro NotifyShell
  System::Call 'shell32::SHChangeNotify(i 0x08000000, i 0, i 0, i 0)'
!macroend

!macro RegisterAssociation
  ; The file type itself.
  WriteRegStr HKCU "Software\Classes\${APP_REG_NAME}.mp3" "" "MP3 audio file"
  WriteRegStr HKCU "Software\Classes\${APP_REG_NAME}.mp3\DefaultIcon" "" "$INSTDIR\${APP_EXE},0"
  WriteRegStr HKCU "Software\Classes\${APP_REG_NAME}.mp3\shell\open\command" "" '"$INSTDIR\${APP_EXE}" "%1"'

  ; Only "open with", never the default value of .mp3 - taking that over would
  ; steal the association from whatever the user picked before. Becoming the
  ; default is what the --set-default call and the Settings app are for.
  WriteRegStr HKCU "Software\Classes\.mp3\OpenWithProgids" "${APP_REG_NAME}.mp3" ""

  ; Makes Rizumu a candidate in "Open with" and in Default apps.
  WriteRegStr HKCU "Software\Classes\Applications\${APP_EXE}" "FriendlyAppName" "${APP_NAME}"
  WriteRegStr HKCU "Software\Classes\Applications\${APP_EXE}\shell\open\command" "" '"$INSTDIR\${APP_EXE}" "%1"'
  WriteRegStr HKCU "Software\Classes\Applications\${APP_EXE}\SupportedTypes" ".mp3" ""

  WriteRegStr HKCU "Software\${APP_REG_NAME}" "Version" "${VERSION}"
  WriteRegStr HKCU "Software\${APP_REG_NAME}" "InstallDir" "$INSTDIR"

  WriteRegStr HKCU "Software\${APP_REG_NAME}\Capabilities" "ApplicationName" "${APP_NAME}"
  WriteRegStr HKCU "Software\${APP_REG_NAME}\Capabilities" "ApplicationDescription" "${APP_DESC}"
  WriteRegStr HKCU "Software\${APP_REG_NAME}\Capabilities" "ApplicationIcon" "$INSTDIR\${APP_EXE},0"
  WriteRegStr HKCU "Software\${APP_REG_NAME}\Capabilities\FileAssociations" ".mp3" "${APP_REG_NAME}.mp3"
  WriteRegStr HKCU "Software\RegisteredApplications" "${APP_REG_NAME}" "Software\${APP_REG_NAME}\Capabilities"
!macroend

!macro UnregisterAssociation
  DeleteRegKey HKCU "Software\Classes\${APP_REG_NAME}.mp3"
  DeleteRegValue HKCU "Software\Classes\.mp3\OpenWithProgids" "${APP_REG_NAME}.mp3"
  DeleteRegKey HKCU "Software\Classes\Applications\${APP_EXE}"
  DeleteRegValue HKCU "Software\RegisteredApplications" "${APP_REG_NAME}"
  DeleteRegKey HKCU "Software\${APP_REG_NAME}"
!macroend

; ---------------------------------------------------------------- install run

Function .onInit
!if ${THEMED}
  ; The welcome page paints a bitmap and it is drawn before any section runs.
  !insertmacro UnpackThemeBitmaps
!endif

  ; A second copy of the same installer should not run next to the first one.
  System::Call 'kernel32::CreateMutex(p 0, i 0, t "RizumuSetupMutex") p .r1 ?e'
  Pop $0

  ${If} $0 != 0
    MessageBox MB_ICONSTOP|MB_OK "Установка Rizumu уже запущена."
    Abort
  ${EndIf}

  StrCpy $DesktopShortcut "1"
  StrCpy $SetDefaultPlayer "0"
  StrCpy $LaunchApp "1"
!if ${THEMED}
  StrCpy $hFooter "0"
!endif

  ; $INSTDIR is not touched here on purpose. NSIS fills it from /D before this
  ; function runs and strips /D from the parameter list, so any "remember the
  ; previous folder" logic here would silently win over a scripted install.
FunctionEnd

Section "Install" SecInstall
  SetShellVarContext current
  SetOutPath "$INSTDIR"

  ; The default is to print every extracted file into the details list. With
  ; four thousand files that is four thousand list updates - the single most
  ; expensive thing on the install page after the decompression itself.
  ; One line that says what is happening, then the details are switched off
  ; entirely: NSIS would otherwise rewrite the status line for each of the four
  ; thousand files, which costs time and reads like a log dump.
  SetDetailsPrint textonly
  DetailPrint "Распаковка Rizumu ${VERSION}..."
  SetDetailsPrint none

  ; Symbols and import libraries are build leftovers and only add weight.
  File /r /x *.pdb /x *.lib /x *.dll.a /x *.exp /x *.ilk "${BUNDLE_DIR}\*"

  ; No SetDetailsPrint "both" here on purpose: NSIS treats it as "show the
  ; details list", and the list then covers the page for the rest of the run.
  ; The status line keeps its last message instead, which is all that is wanted.

  ; Shortcuts.
  CreateDirectory "$SMPROGRAMS\${APP_NAME}"
  CreateShortCut "$SMPROGRAMS\${APP_NAME}\${APP_NAME}.lnk" "$INSTDIR\${APP_EXE}" "" "$INSTDIR\${APP_EXE}" 0
  CreateShortCut "$SMPROGRAMS\${APP_NAME}\Удалить ${APP_NAME}.lnk" "$INSTDIR\uninstall.exe"

  ${If} $DesktopShortcut == "1"
    CreateShortCut "$DESKTOP\${APP_NAME}.lnk" "$INSTDIR\${APP_EXE}" "" "$INSTDIR\${APP_EXE}" 0
  ${EndIf}

  !insertmacro RegisterAssociation

  WriteUninstaller "$INSTDIR\uninstall.exe"

  ; Add/Remove programs entry. The size is measured by the build script and
  ; passed in: walking 4000 files with GetSize would add seconds to every
  ; install just to fill one registry value.
  WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_REG_NAME}" "DisplayName" "${APP_NAME}"
  WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_REG_NAME}" "DisplayVersion" "${VERSION}"
  WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_REG_NAME}" "DisplayIcon" "$INSTDIR\${APP_EXE},0"
  WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_REG_NAME}" "Publisher" "${APP_PUBLISHER}"
  WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_REG_NAME}" "InstallLocation" "$INSTDIR"
  WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_REG_NAME}" "UninstallString" '"$INSTDIR\uninstall.exe"'
  WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_REG_NAME}" "QuietUninstallString" '"$INSTDIR\uninstall.exe" /S'
  WriteRegDWORD HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_REG_NAME}" "NoModify" 1
  WriteRegDWORD HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_REG_NAME}" "NoRepair" 1
  WriteRegDWORD HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_REG_NAME}" "EstimatedSize" ${APP_SIZE_KB}

  !insertmacro NotifyShell

!if ${THEMED}
  ; The last thing the install page does is leave the main button dead looking.
  ; NSIS disables it when the section starts and switches it back on only after
  ; the section returns - and it never repaints it, because by then the caption
  ; already reads "Next >" and nothing about it changes. The button's face is a
  ; child window painted by ui-theme.nsh, so it simply kept the greyed-out look
  ; it was given while the files were being written: a finished install that
  ; looks hung.
  ;
  ; So the last statement of the section turns the button on and repaints it.
  ; This has to happen here and not in .onInstSuccess: that callback only runs
  ; when the wizard is already closing, far too late to be seen.
  GetDlgItem $0 $HWNDPARENT 1
  ${If} $0 != 0
    EnableWindow $0 1
    Call PaintWizardButtons
  ${EndIf}
!endif

  StrCpy $InstallDone "1"
SectionEnd

; ------------------------------------------------------------------- finishes

!if ${THEMED} == 0
; The plain build's counterpart to FinishPageLeave. Same two actions, same
; moment: the wizard is still alive when they run, which is what makes the
; launched player actually survive.
Function FinishLeavePlain
  ${If} $InstallDone != "1"
    Return
  ${EndIf}

  ; Windows does not let an application take a file type silently - the user has
  ; to confirm it. --set-default opens the system dialog with Rizumu selected.
  ${If} $SetDefaultPlayer == "1"
    Exec '"$INSTDIR\${APP_EXE}" --set-default'
  ${EndIf}

  ${If} $LaunchApp == "1"
    Exec '"$INSTDIR\${APP_EXE}"'
  ${EndIf}
FunctionEnd
!endif

; ------------------------------------------------------------------ uninstall

Section "Uninstall"
  SetShellVarContext current

  ; Close a running player first, otherwise its files stay locked.
  nsExec::Exec 'taskkill /F /IM ${APP_EXE}'
  Pop $0
  Sleep 400

  Delete "$SMPROGRAMS\${APP_NAME}\${APP_NAME}.lnk"
  Delete "$SMPROGRAMS\${APP_NAME}\Удалить ${APP_NAME}.lnk"
  RMDir "$SMPROGRAMS\${APP_NAME}"
  Delete "$DESKTOP\${APP_NAME}.lnk"

  !insertmacro UnregisterAssociation

  DeleteRegKey HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_REG_NAME}"

  ; The runtime is thousands of files; deleting the tree in one call is far
  ; quicker than RMDir recursion and it also removes whatever was left behind.
  RMDir /r "$INSTDIR"

  !insertmacro NotifyShell
SectionEnd
