; Themed pages for the Rizumu installer.
;
; NSIS cannot restyle its own wizard chrome, so each custom page paints a
; full-size bitmap that carries the background, the card, the accent bar and the
; app icon, and the text is drawn with real controls on top of it - crisp,
; localisable, and readable by a screen reader.
;
; Colours are the player's own, sampled from a screenshot of the running app:
;   window #222226    card #2a2a30    border #3c3c46    accent #5662f6
;
; Two notations are needed and mixing them up is invisible until the page is
; rendered. SetCtlColors takes plain 0xRRGGBB, while the GDI calls and
; DwmSetWindowAttribute take COLORREF, which is 0x00BBGGRR - the same colour
; with the red and blue bytes swapped.

!ifndef UI_THEME_INCLUDED
!define UI_THEME_INCLUDED

!include "nsDialogs.nsh"
!include "WinMessages.nsh"
!include "LogicLib.nsh"

; Compile with !define TRACE to get a line-by-line log of the button painter in
; %TEMP%\rizumu-trace.txt. The escapes are written out rather than embedded, a
; literal line break inside a string is a script error.
!macro TraceLine text
  !ifdef TRACE
    FileOpen $hTrace "$TEMP\rizumu-trace.txt" a
    FileWrite $hTrace "${text}$\r$\n"
    FileClose $hTrace
  !endif
!macroend

Var hTrace

!ifndef SS_BITMAP
  !define SS_BITMAP 0x0000000E
!endif
!ifndef SS_REALSIZECONTROL
  !define SS_REALSIZECONTROL 0x00000080
!endif
!ifndef WS_VISIBLE
  !define WS_VISIBLE 0x10000000
!endif

!define RGB_WINDOW "0x222226"
!define RGB_CARD "0x2A2A30"
!define RGB_TEXT "0xFFFFFF"
!define RGB_MUTED "0x8F8F9A"
!define RGB_ACCENT "0x5662F6"

!define REF_WINDOW "0x00262222"
!define REF_CARD "0x00302A2A"
!define REF_BORDER "0x00463C3C"
!define REF_TEXT "0x00FFFFFF"
!define REF_MUTED "0x009A8F8F"
; Buttons are dark, not accent coloured: the accent is reserved for the progress
; bar and the bar down the card, and a filled accent button pulled the eye away
; from the page.
!define REF_BTN "0x003C3434"        ; #34343c
!define REF_BTN_EDGE "0x00564A4A"   ; #4a4a56
!define REF_BTN2 "0x002B2626"       ; #26262b
!define REF_BTN2_EDGE "0x00463C3C"  ; #3c3c46
!define REF_ACCENT "0x00F66256"

; The strip the buttons stand on. It is one flat colour rather than a gradient so
; the corners outside a button's rounded face can be filled with exactly it.
!define RGB_FOOTER "0x1A1A1E"
!define REF_FOOTER "0x001E1A1A"

; Window messages used by the install page. WinMessages.nsh already carries the
; progress bar ones, so they are only defined here when it does not.
!ifndef PBM_SETBARCOLOR
  !define PBM_SETBARCOLOR 0x0409
!endif
!ifndef PBM_SETBKCOLOR
  !define PBM_SETBKCOLOR 0x2001
!endif
!ifndef LVM_SETBKCOLOR
  !define LVM_SETBKCOLOR 0x1001
!endif
!ifndef LVM_SETTEXTCOLOR
  !define LVM_SETTEXTCOLOR 0x1024
!endif
!ifndef LVM_SETTEXTBKCOLOR
  !define LVM_SETTEXTBKCOLOR 0x1026
!endif

; The artwork is drawn for this box and stretched to whatever the page turns out
; to be, so a different DPI or font size cannot leave a white edge behind.
!define PAGE_W 410
!define PAGE_H 230

; The page bitmaps are unpacked into $PLUGINSDIR during .onInit, before the
; welcome page is drawn. ReserveFile would be the obvious tool, but it only
; extracts on demand and nothing on a page ever asks for the file, so the
; bitmap simply never appeared.
!macro UnpackThemeBitmaps
  InitPluginsDir
  SetOutPath "$PLUGINSDIR"
  File /oname=page.bmp "ui\page.bmp"
  File /oname=footer.bmp "ui\footer.bmp"
  File /oname=install.bmp "ui\install.bmp"
!macroend

Var hPageBitmap
Var hPageImage
Var hFooter

; ------------------------------------------------------------------- buttons
;
; Windows paints its push buttons itself and ignores every colour a script can
; set; the dark themes of Windows 11 do not reach them either. Turning them into
; bitmap buttons does work, but the stock frame keeps drawing a one pixel light
; line around the face - and that line is what stayed visible.
;
; So the buttons keep their native behaviour and are covered instead: a static
; window, drawn with GDI in the player's palette, sits directly on top of each
; one. A static answers HTTRANSPARENT to hit testing, so clicks, hover and
; keyboard presses all still reach the button underneath; only the appearance is
; replaced. Drawing at the button's real size keeps it right at any DPI.

Var hBtnRect
Var hBtnPtr
Var hBtnW
Var hBtnH
Var hBtnX
Var hBtnY
Var hStyle
Var hBtnDc
Var hBtnMemDc
Var hBtnBmp
Var hBtnOld

Var hOverlayPrimary
Var hOverlayCancel
Var hOverlayBack

Var hPrimaryLabel
Var hCancelLabel
Var hBackLabel

; $0 button, $1 fill, $2 text colour, $3 border, $4 label - all COLORREF, since
; this is GDI. $5 is the overlay to reuse, or 0 to make one; it comes back in $5.
Function PaintButton
  ${If} $0 == 0
    Return
  ${EndIf}

  ; ${If} compares strings, and an unset variable is "" rather than "0", so the
  ; empty case has to be folded in explicitly or the overlay is never made.
  ${If} $5 == ""
    StrCpy $5 0
  ${EndIf}

  !insertmacro TraceLine "button=$0 overlay=$5"

  ; The overlay is painted whether or not the button reports itself visible:
  ; during a custom page callback NSIS has not shown its button row yet, so
  ; IsWindowVisible is still false here and the face would never be drawn.
  ; Pages that hide a button hide its overlay explicitly instead.

  ; One shared RECT for the button box and the DrawText box.
  ${If} $hBtnRect == ""
    System::Alloc 16
    Pop $hBtnRect
  ${EndIf}

  System::Call 'user32::GetWindowRect(p $0, p $hBtnRect)'
  StrCpy $hBtnPtr $hBtnRect
  System::Call '*$hBtnPtr(i .r6, i .r7, i .r8, i .r9)'
  !insertmacro TraceLine "  rect ptr=$hBtnPtr l=$6 t=$7 r=$8 b=$9"
  IntOp $8 $8 - $6 ; width
  IntOp $9 $9 - $7 ; height
  ${If} $8 <= 0
    Return
  ${EndIf}
  StrCpy $hBtnW $8
  StrCpy $hBtnH $9

  ; The overlay is a *child of the button*, not a sibling of it: a child window
  ; is always painted after its parent and always above it, so no amount of
  ; z-order shuffling by NSIS can put the button's light face back on top. It
  ; also inherits the button's visibility, which is what makes the hidden Cancel
  ; button on the last page disappear without any extra work.
  ;
  ; WS_CLIPCHILDREN is the other half of that: without it the button's own
  ; WM_PAINT paints straight through the child's area, which is exactly what
  ; happened when NSIS disabled the button on the install page and it redrew
  ; itself over the face. The plain 32-bit style calls are used deliberately -
  ; the *Ptr forms silently did nothing here.
  System::Call 'user32::GetWindowLongW(p $0, i -16) i .r8'
  IntOp $hStyle $8 & 0x02000000
  ${If} $hStyle == 0
    IntOp $8 $8 | 0x02000000
    System::Call 'user32::SetWindowLongW(p $0, i -16, i r8)'
  ${EndIf}

  ${If} $5 == 0
    System::Call 'user32::CreateWindowExW(i 0, w "Static", w "", i 0x5400000E, i 0, i 0, i $hBtnW, i $hBtnH, p $0, p 0, p 0, p 0) p .r5'
    ${If} $5 == 0
      Return
    ${EndIf}
  ${EndIf}

  System::Call 'user32::SetWindowPos(p $5, p 0, i 0, i 0, i $hBtnW, i $hBtnH, i 0x14)'
  System::Call 'user32::ShowWindow(p $5, i 8)' ; SW_SHOWNA

  !insertmacro TraceLine "  placed overlay=$5 on $0 size $hBtnW x $hBtnH"

  StrCpy $hBtnPtr $hBtnRect
  System::Call '*$hBtnPtr(i 0, i 0, i $hBtnW, i $hBtnH)'

  ; Every handle comes back through a register: System::Call can only write
  ; results to $0-$9, never straight into a named variable.
  System::Call 'user32::GetDC(p $5) p .r6'
  StrCpy $hBtnDc $6
  System::Call 'gdi32::CreateCompatibleDC(p $hBtnDc) p .r6'
  StrCpy $hBtnMemDc $6
  System::Call 'gdi32::CreateCompatibleBitmap(p $hBtnDc, i $hBtnW, i $hBtnH) p .r6'
  StrCpy $hBtnBmp $6
  System::Call 'gdi32::SelectObject(p $hBtnMemDc, p $hBtnBmp) p .r6'
  StrCpy $hBtnOld $6

  ; A rounded face leaves four small triangles outside it, and a compatible
  ; bitmap starts out black there. Filling with the footer's own colour first
  ; makes them vanish into the strip.
  System::Call 'gdi32::CreateSolidBrush(i ${REF_FOOTER}) p .r6'
  System::Call 'user32::FillRect(p $hBtnMemDc, p $hBtnRect, p r6)'
  System::Call 'gdi32::DeleteObject(p r6)'

  ; The face: one RoundRect with a solid brush and a one pixel pen.
  System::Call 'gdi32::CreateSolidBrush(i r1) p .r6'
  System::Call 'gdi32::SelectObject(p $hBtnMemDc, p r6) p .r7'
  System::Call 'gdi32::CreatePen(i 0, i 1, i r3) p .r7'
  System::Call 'gdi32::SelectObject(p $hBtnMemDc, p r7) p .r6'
  System::Call 'gdi32::RoundRect(p $hBtnMemDc, i 0, i 0, i $hBtnW, i $hBtnH, i 10, i 10)'

  ; The label, in the button's own font so it matches the rest of the wizard.
  System::Call 'gdi32::SetBkMode(p $hBtnMemDc, i 1)'
  System::Call 'gdi32::SetTextColor(p $hBtnMemDc, i r2)'
  System::Call 'user32::SendMessageW(p $0, i 0x31, p 0, p 0) p .r6' ; WM_GETFONT
  System::Call 'gdi32::SelectObject(p $hBtnMemDc, p r6) p .r7'
  System::Call 'user32::DrawTextW(p $hBtnMemDc, t r4, i -1, p $hBtnRect, i 0x25)'

  System::Call 'gdi32::SelectObject(p $hBtnMemDc, p $hBtnOld)'
  System::Call 'gdi32::DeleteDC(p $hBtnMemDc)'
  System::Call 'user32::ReleaseDC(p $5, p $hBtnDc)'

  SendMessage $5 0x0172 0 $hBtnBmp ; STM_SETIMAGE, IMAGE_BITMAP
  System::Call 'user32::InvalidateRect(p $5, p 0, i 1)'

  !insertmacro TraceLine "  painted bmp=$hBtnBmp"
FunctionEnd

; Repaints the three wizard buttons. NSIS writes their captions on every page
; change and the caption is what gets read here, so this has to run after the
; page has been set up - and again when NSIS relabels the main button once the
; files are in place.
Function PaintWizardButtons
  ; Next / Install / Close: the one button the wizard highlights. It is greyed
  ; out while the files are being written, so the enabled state decides the
  ; palette for every button here, not just Back.
  GetDlgItem $0 $HWNDPARENT 1
  ${If} $0 != 0
    System::Call 'user32::GetWindowTextW(p $0, t .r4, i 128)'
    ${If} $4 == ""
      StrCpy $4 $hPrimaryLabel
    ${Else}
      StrCpy $hPrimaryLabel $4
    ${EndIf}
    StrCpy $1 ${REF_BTN}
    StrCpy $2 ${REF_TEXT}
    StrCpy $3 ${REF_BTN_EDGE}
    System::Call 'user32::IsWindowEnabled(p $0) i .r7'
    ${If} $7 == 0
      StrCpy $1 ${REF_WINDOW}
      StrCpy $2 ${REF_MUTED}
      StrCpy $3 ${REF_WINDOW}
    ${EndIf}
    StrCpy $5 $hOverlayPrimary
    Call PaintButton
    StrCpy $hOverlayPrimary $5
  ${EndIf}

  ; Cancel.
  GetDlgItem $0 $HWNDPARENT 2
  ${If} $0 != 0
    System::Call 'user32::GetWindowTextW(p $0, t .r4, i 128)'
    ${If} $4 == ""
      StrCpy $4 $hCancelLabel
    ${Else}
      StrCpy $hCancelLabel $4
    ${EndIf}
    StrCpy $1 ${REF_BTN2}
    StrCpy $2 ${REF_TEXT}
    StrCpy $3 ${REF_BTN2_EDGE}
    System::Call 'user32::IsWindowEnabled(p $0) i .r7'
    ${If} $7 == 0
      StrCpy $1 ${REF_WINDOW}
      StrCpy $2 ${REF_MUTED}
      StrCpy $3 ${REF_WINDOW}
    ${EndIf}
    StrCpy $5 $hOverlayCancel
    Call PaintButton
    StrCpy $hOverlayCancel $5
  ${EndIf}

  ; Back, which is greyed out on the first page.
  GetDlgItem $0 $HWNDPARENT 3
  ${If} $0 != 0
    System::Call 'user32::GetWindowTextW(p $0, t .r4, i 128)'
    ${If} $4 == ""
      StrCpy $4 $hBackLabel
    ${Else}
      StrCpy $hBackLabel $4
    ${EndIf}
    StrCpy $1 ${REF_BTN2}
    StrCpy $2 ${REF_TEXT}
    StrCpy $3 ${REF_BTN2_EDGE}
    System::Call 'user32::IsWindowEnabled(p $0) i .r7'
    ${If} $7 == 0
      StrCpy $1 ${REF_WINDOW}
      StrCpy $2 ${REF_MUTED}
      StrCpy $3 ${REF_WINDOW}
    ${EndIf}
    StrCpy $5 $hOverlayBack
    Call PaintButton
    StrCpy $hOverlayBack $5
  ${EndIf}
FunctionEnd

; The stock progress bar draws a one pixel sunken frame in the system's light
; face colours - grey on top, white underneath - and no message recolours it.
; That frame turns out to be the control's own non-client border, so a child
; window can never paint over it: the cover has to be a *sibling* of the bar,
; sized to the whole window rect and clipped to a one pixel ring.
;
; $0 the bar, $6 the page it lives on, $5 the cover to reuse or 0. $5 comes back.
Function CoverProgressFrame
  ${If} $0 == 0
    Return
  ${EndIf}
  ${If} $5 == ""
    StrCpy $5 0
  ${EndIf}

  System::Call 'user32::GetWindowRect(p $0, p $hBtnRect)'
  System::Call 'user32::MapWindowPoints(p 0, p $6, p $hBtnRect, i 2)'
  StrCpy $hBtnPtr $hBtnRect
  System::Call '*$hBtnPtr(i .r7, i .r8, i .r9, i .r2)'
  IntOp $9 $9 - $7
  IntOp $2 $2 - $8
  ${If} $9 <= 2
    Return
  ${EndIf}
  StrCpy $hBtnX $7
  StrCpy $hBtnY $8
  StrCpy $hBtnW $9
  StrCpy $hBtnH $2

  ; Without WS_CLIPSIBLINGS the bar paints its frame straight back over the
  ; cover on every position update - and it updates once per file.
  System::Call 'user32::GetWindowLongW(p $0, i -16) i .r8'
  IntOp $hStyle $8 & 0x04000000
  ${If} $hStyle == 0
    IntOp $8 $8 | 0x04000000
    System::Call 'user32::SetWindowLongW(p $0, i -16, i r8)'
  ${EndIf}

  ; A solid bitmap of the page colour; the region is what limits it to the ring.
  System::Call 'user32::GetDC(p $6) p .r8'
  StrCpy $hBtnDc $8
  System::Call 'gdi32::CreateCompatibleDC(p $hBtnDc) p .r8'
  StrCpy $hBtnMemDc $8
  System::Call 'gdi32::CreateCompatibleBitmap(p $hBtnDc, i $hBtnW, i $hBtnH) p .r8'
  StrCpy $hBtnBmp $8
  System::Call 'gdi32::SelectObject(p $hBtnMemDc, p $hBtnBmp) p .r8'
  StrCpy $hBtnOld $8
  StrCpy $hBtnPtr $hBtnRect
  System::Call '*$hBtnPtr(i 0, i 0, i $hBtnW, i $hBtnH)'
  System::Call 'gdi32::CreateSolidBrush(i ${REF_WINDOW}) p .r8'
  System::Call 'user32::FillRect(p $hBtnMemDc, p $hBtnRect, p r8)'
  System::Call 'gdi32::DeleteObject(p r8)'
  System::Call 'gdi32::SelectObject(p $hBtnMemDc, p $hBtnOld)'
  System::Call 'gdi32::DeleteDC(p $hBtnMemDc)'
  System::Call 'user32::ReleaseDC(p $6, p $hBtnDc)'

  ${If} $5 == 0
    System::Call 'user32::CreateWindowExW(i 0, w "Static", w "", i 0x5400000E, i $hBtnX, i $hBtnY, i $hBtnW, i $hBtnH, p $6, p 0, p 0, p 0) p .r5'
    ${If} $5 == 0
      Return
    ${EndIf}

    IntOp $7 $hBtnW - 1
    IntOp $8 $hBtnH - 1
    System::Call 'gdi32::CreateRectRgn(i 0, i 0, i $hBtnW, i $hBtnH) p .r2'
    System::Call 'gdi32::CreateRectRgn(i 1, i 1, i r7, i r8) p .r9'
    System::Call 'gdi32::CombineRgn(p r2, p r2, p r9, i 4)' ; RGN_DIFF
    System::Call 'gdi32::DeleteObject(p r9)'
    System::Call 'user32::SetWindowRgn(p $5, p r2, i 1)'
  ${EndIf}

  ; HWND_TOP: a window created on an already-visible dialog lands at the bottom
  ; of its siblings' z-order here, not the top, so the cover has to be raised.
  System::Call 'user32::SetWindowPos(p $5, p 0, i $hBtnX, i $hBtnY, i $hBtnW, i $hBtnH, i 0x10)'
  SendMessage $5 0x0172 0 $hBtnBmp ; STM_SETIMAGE, IMAGE_BITMAP
  System::Call 'user32::ShowWindow(p $5, i 8)'
FunctionEnd

Var hDesktopChk
Var hDefaultChk
Var hLaunchChk
Var hOverlayDetails
Var hOverlayProgress
Var hPage

; Paints the page background. It has to be created *after* the controls: in a
; nsDialogs page an earlier child ends up above a later one, so creating the
; bitmap first painted it straight over the text.
;
; Expects $0 to hold the page dialog returned by nsDialogs::Create.
Function PaintPageBackground
  ${NSD_CreateBitmap} 0 0 ${PAGE_W} ${PAGE_H} ""
  Pop $hPageBitmap

  ${NSD_SetImage} $hPageBitmap "$PLUGINSDIR\page.bmp" $hPageImage

  ; A static sizes itself to its bitmap, so the artwork stayed 420 px wide in a
  ; 426 px page and the wizard's own light background showed through at both
  ; edges. SS_REALSIZECONTROL makes the static scale the bitmap instead of
  ; clipping it, which is what lets one artwork fill any window width.
  System::Call 'user32::GetWindowLongW(p $hPageBitmap, i -16) i .r1'
  IntOp $1 $1 | ${SS_REALSIZECONTROL}
  System::Call 'user32::SetWindowLongW(p $hPageBitmap, i -16, i r1)'

  ; nsDialogs::Create 1018 builds the page at a fixed size and the wizard
  ; centres it inside a slightly larger client area, so 8 px of the wizard's own
  ; background showed at both sides. The page is stretched to the full client
  ; width, but only down to its own bottom edge: the wizard's button row lives
  ; below that, and stretching any further painted the artwork over the buttons.
  System::Alloc 16
  Pop $2
  System::Call 'user32::GetWindowRect(p $0, p r2)'
  System::Call 'user32::MapWindowPoints(p 0, p $HWNDPARENT, p r2, i 2)'
  System::Call '*$2(i .r3, i .r4, i .r5, i .r6)' ; page left, top, right, bottom

  System::Call 'user32::GetClientRect(p $HWNDPARENT, p r2)'
  System::Call '*$2(i, i, i .r7, i .r8)' ; client width, height
  System::Free $2

  ${If} $7 > 0
  ${AndIf} $6 > 0
    System::Call 'user32::SetWindowPos(p $0, p 0, i 0, i 0, i r7, i r6, i 0x14)'
    System::Call 'user32::SetWindowPos(p $hPageBitmap, p 0, i 0, i 0, i r7, i r6, i 0x14)'

    ; Below the page sits the wizard's own button strip: a light separator line
    ; and the branding text, both painted by NSIS and both staying light whatever
    ; the page does. A plain child window of the wizard, carrying a stretched
    ; bitmap, covers them.
    ;
    ; The strip is placed directly under the Cancel button rather than at the
    ; bottom of the z-order, so the buttons keep drawing on top of it while it
    ; still covers the separator and the branding text. WS_CLIPSIBLINGS is what
    ; makes that order mean anything: without it a child window may paint over
    ; its siblings whatever the order is, and the strip hid the buttons.
    ${If} $hFooter == 0
    ${AndIf} $8 > $6
      IntOp $3 $8 - $6
      System::Call 'user32::CreateWindowExW(i 0, w "Static", w "", i 0x5400008E, i 0, i r6, i r7, i r3, p $HWNDPARENT, p 0, p 0, p 0) p .r4'
      ${If} $4 != 0
        StrCpy $hFooter $4
        System::Call 'user32::LoadImageW(p 0, w "$PLUGINSDIR\footer.bmp", i 0, i 0, i 0, i 0x10) p .r4'
        SendMessage $hFooter 0x0172 0 $4

        GetDlgItem $4 $HWNDPARENT 2 ; Cancel
        ${If} $4 == 0
          StrCpy $4 1 ; HWND_BOTTOM
        ${EndIf}
        System::Call 'user32::SetWindowPos(p $hFooter, p r4, i 0, i 0, i 0, i 0, i 0x13)'
      ${EndIf}
    ${EndIf}
  ${EndIf}
FunctionEnd

; Hides the two pieces of chrome NSIS draws under the page itself: the etched
; separator line above the buttons and the branding text in the corner. Both are
; plain statics of the wizard and neither carries WS_CLIPSIBLINGS, so they paint
; over the footer strip whatever the z-order says - hiding them is the only way
; to keep the footer a single flat colour.
Function HideWizardChrome
  ${If} $hFooter == 0
    Return
  ${EndIf}

  System::Alloc 16
  Pop $5

  StrCpy $2 0
  ${Do}
    System::Call 'user32::FindWindowExW(p $HWNDPARENT, p r2, w "Static", p 0) p .r3'
    ${If} $3 == 0
      ${ExitDo}
    ${EndIf}
    StrCpy $2 $3

    ${If} $3 != $hFooter
      System::Call 'user32::GetWindowRect(p $3, p r5)'
      System::Call '*$5(i, i .r6, i, i .r7)'
      IntOp $7 $7 - $6 ; height

      ${If} $7 <= 3
        System::Call 'user32::ShowWindow(p $3, i 0)'
      ${Else}
        System::Call 'user32::GetWindowTextLengthW(p $3) i .r7'
        ${If} $7 > 0
          System::Call 'user32::ShowWindow(p $3, i 0)'
        ${EndIf}
      ${EndIf}
    ${EndIf}
  ${Loop}

  System::Free $5
FunctionEnd

; Adds a label with an explicit font size and colour. The background is left
; transparent so the artwork behind it shows through untouched - a flat fill
; would only match the card by coincidence and reads as a lighter rectangle
; around the text as soon as the gradient shifts.
!macro PageLabel handleVar x y w h text size weight color
  ${NSD_CreateLabel} ${x} ${y} ${w} ${h} "${text}"
  Pop ${handleVar}
  CreateFont $9 "Segoe UI" "${size}" "${weight}"
  SendMessage ${handleVar} ${WM_SETFONT} $9 1
  SetCtlColors ${handleVar} ${color} transparent
!macroend

; A checkbox is drawn by the theme engine, so SetCtlColors only reaches its
; caption - the little box itself stays a white square on the dark card. The
; dark variant of the theme is asked for anyway (it helps on some builds), but
; with the caption colours set the box stays light; a transparent background is
; not an option either, the control fills it with the parent's brush.
!macro PageCheckBox handleVar x y w h text
  ${NSD_CreateCheckBox} ${x} ${y} ${w} ${h} "${text}"
  Pop ${handleVar}
  System::Call 'uxtheme::SetWindowTheme(p ${handleVar}, w "DarkMode_Explorer", w "DarkMode_Explorer")'
  SetCtlColors ${handleVar} ${RGB_TEXT} ${RGB_CARD}
!macroend

Function WelcomePageShow
  nsDialogs::Create 1018
  Pop $0
  ${If} $0 == error
    Abort
  ${EndIf}

  !insertmacro PageLabel $1 86 20 300 26 "Rizumu" "15" "700" ${RGB_TEXT}
  !insertmacro PageLabel $1 86 48 300 14 "версия ${VERSION}" "9" "400" ${RGB_MUTED}

  !insertmacro PageLabel $1 28 84 350 14 "Лёгкий музыкальный плеер на C#, GTK4 и raylib." "9" "400" ${RGB_MUTED}
  !insertmacro PageLabel $1 28 100 350 14 "Установка займёт несколько секунд." "9" "400" ${RGB_MUTED}

  !insertmacro PageCheckBox $hDesktopChk 28 134 360 16 "Создать ярлык на рабочем столе"
  ${If} $DesktopShortcut == "1"
    ${NSD_Check} $hDesktopChk
  ${EndIf}

  !insertmacro PageCheckBox $hDefaultChk 28 158 360 16 "Сделать Rizumu плеером по умолчанию"
  ${If} $SetDefaultPlayer == "1"
    ${NSD_Check} $hDefaultChk
  ${EndIf}
  !insertmacro PageLabel $1 28 196 350 14 "MIT · Lahanig" "8" "400" ${RGB_MUTED}

  Call PaintPageBackground
  Call HideWizardChrome
  Call PaintWizardButtons

  nsDialogs::Show
FunctionEnd

Function WelcomePageLeave
  ${NSD_GetState} $hDesktopChk $0
  ${If} $0 == ${BST_CHECKED}
    StrCpy $DesktopShortcut "1"
  ${Else}
    StrCpy $DesktopShortcut "0"
  ${EndIf}

  ${NSD_GetState} $hDefaultChk $0
  ${If} $0 == ${BST_CHECKED}
    StrCpy $SetDefaultPlayer "1"
  ${Else}
    StrCpy $SetDefaultPlayer "0"
  ${EndIf}
FunctionEnd

Function FinishPageShow
  nsDialogs::Create 1018
  Pop $0
  ${If} $0 == error
    Abort
  ${EndIf}

  !insertmacro PageLabel $1 86 20 300 26 "Готово" "15" "700" ${RGB_TEXT}
  !insertmacro PageLabel $1 86 48 300 14 "Rizumu ${VERSION} установлен" "9" "400" ${RGB_MUTED}

  !insertmacro PageLabel $1 28 84 350 34 "Плеер готов к работе. Открывайте файлы из проводника или перетаскивайте их в окно, чтобы добавить в плейлист." "9" "400" ${RGB_MUTED}

  !insertmacro PageCheckBox $hLaunchChk 28 134 360 16 "Запустить Rizumu"
  ${If} $LaunchApp == "1"
    ${NSD_Check} $hLaunchChk
  ${EndIf}

  !insertmacro PageLabel $1 28 196 350 14 "MIT · Lahanig" "8" "400" ${RGB_MUTED}

  Call PaintPageBackground
  Call HideWizardChrome
  Call PaintWizardButtons

  ; Nothing is left to cancel once the files are on disk. Hiding the button also
  ; hides the face drawn inside it, since that is its child.
  GetDlgItem $0 $HWNDPARENT 2
  ShowWindow $0 ${SW_HIDE}

  nsDialogs::Show
FunctionEnd

Function FinishPageLeave
  ${NSD_GetState} $hLaunchChk $0
  ${If} $0 == ${BST_CHECKED}
    StrCpy $LaunchApp "1"
  ${Else}
    StrCpy $LaunchApp "0"
  ${EndIf}

  ; Launching from here rather than from .onGUIEnd on purpose. That callback does
  ; run, and $InstallDone and $LaunchApp are both correct inside it, but the app
  ; it started with Exec did not reliably survive the installer's own shutdown -
  ; roughly every other run it never appeared. Starting it while the wizard is
  ; still alive is what every other installer does, and it is deterministic: this
  ; function runs exactly once, on the click that leaves the last page.
  ${If} $SetDefaultPlayer == "1"
    Exec '"$INSTDIR\${APP_EXE}" --set-default'
  ${EndIf}

  ${If} $LaunchApp == "1"
    Exec '"$INSTDIR\${APP_EXE}"'
  ${EndIf}
FunctionEnd

; ---------------------------------------------------------------------------
; The install page is NSIS' own and offers no custom-draw hook, so its controls
; are recoloured once the page is on screen. NSIS builds every page as a child
; "#32770" dialog of the wizard, which is what the first FindWindowEx retrieves.
Function InstFilesPageShow
  System::Call 'user32::FindWindowExW(p $HWNDPARENT, p 0, w "#32770", p 0) p .r0'
  ${If} $0 == 0
    Return
  ${EndIf}

  ; The page's own background cannot be recoloured: under visual styles the
  ; dialog paints itself from the theme and ignores the class brush, and
  ; SetClassLongPtr returns success while changing nothing. So the page gets an
  ; artwork of its own, pushed to the bottom of the z-order, exactly like the
  ; strip under the buttons. WS_CLIPSIBLINGS keeps it from painting over the
  ; controls above it.
  ;
  ; The stock page is also narrower than the wizard - it sits inset by about ten
  ; pixels on each side - so the artwork only covers the page itself and the
  ; margins behind it would stay light. A second copy, parented to the wizard and
  ; placed directly under the page, fills those margins.
  System::Alloc 16
  Pop $2
  System::Call 'user32::GetClientRect(p $HWNDPARENT, p r2)'
  System::Call '*$2(i, i, i .r5, i .r6)' ; client width and height
  System::Call 'user32::GetClientRect(p $0, p r2)'
  System::Call '*$2(i, i, i .r7, i .r8)' ; page width and height
  System::Call 'user32::GetWindowRect(p $0, p r2)'
  System::Call 'user32::MapWindowPoints(p 0, p $HWNDPARENT, p r2, i 2)'
  System::Call '*$2(i, i, i, i .r9)' ; page bottom, in client coordinates
  System::Free $2

  ; Backdrop behind the page margins, below the page in the z-order.
  System::Call 'user32::CreateWindowExW(i 0, w "Static", w "", i 0x5400008E, i 0, i 0, i r5, i r9, p $HWNDPARENT, p 0, p 0, p 0) p .r4'
  ${If} $4 != 0
    System::Call 'user32::LoadImageW(p 0, w "$PLUGINSDIR\install.bmp", i 0, i 0, i 0, i 0x10) p .r1'
    SendMessage $4 0x0172 0 $1
    System::Call 'user32::SetWindowPos(p $4, p $0, i 0, i 0, i 0, i 0, i 0x13)'
  ${EndIf}

  ; The page's own artwork, above the page background.
  System::Call 'user32::CreateWindowExW(i 0, w "Static", w "", i 0x5400008E, i 0, i 0, i r7, i r8, p $0, p 0, p 0, p 0) p .r4'
  ${If} $4 != 0
    SendMessage $4 0x0172 0 $1
  ${EndIf}

  ; Progress bar. A themed bar ignores PBM_SETBARCOLOR and draws its own green,
  ; so the theme is dropped for this one control and the colours are set by
  ; hand. The frame that comes with the classic look is covered separately.
  System::Call 'user32::FindWindowExW(p $0, p 0, w "msctls_progress32", p 0) p .r1'
  ${If} $1 != 0
    System::Call 'uxtheme::SetWindowTheme(p $1, w "", w "")'

    ; PBS_SMOOTH is read once, when the control is created, so setting it here
    ; does nothing and the bar keeps its segmented look. Recreating the control
    ; is not an option - NSIS keeps the original handle and drives it with
    ; PBM_SETPOS - so the segments stay. They read as a meter, which is fine.
    SendMessage $1 ${PBM_SETBKCOLOR} 0 ${REF_CARD}
    SendMessage $1 ${PBM_SETBARCOLOR} 0 ${REF_ACCENT}

    StrCpy $hPage $0
    StrCpy $6 $0
    StrCpy $0 $1
    StrCpy $5 $hOverlayProgress
    Call CoverProgressFrame
    StrCpy $hOverlayProgress $5
    StrCpy $0 $hPage
  ${EndIf}

  ; The details list, hidden until "Show details" is pressed. Its light frame is
  ; not a theme artefact but WS_EX_CLIENTEDGE, which draws a two pixel sunken
  ; edge in the system's face colours whatever the theme is. Clearing the
  ; extended style removes it; the list is then just the page colour with text
  ; on it. A cover would not do here - the list is resized every time the
  ; button toggles it, so a cover would be left behind at the old size.
  System::Call 'user32::FindWindowExW(p $0, p 0, w "SysListView32", p 0) p .r1'
  ${If} $1 != 0
    System::Call 'uxtheme::SetWindowTheme(p $1, w "", w "")'

    System::Call 'user32::GetWindowLongW(p $1, i -20) i .r3'
    IntOp $hStyle $3 & 0x00000200 ; WS_EX_CLIENTEDGE
    ${If} $hStyle != 0
      IntOp $3 $3 - 0x00000200
      System::Call 'user32::SetWindowLongW(p $1, i -20, i r3)'
      System::Call 'user32::SetWindowPos(p $1, p 0, i 0, i 0, i 0, i 0, i 0x37)'
    ${EndIf}

    SendMessage $1 ${LVM_SETBKCOLOR} 0 ${REF_WINDOW}
    SendMessage $1 ${LVM_SETTEXTCOLOR} 0 ${REF_TEXT}
    SendMessage $1 ${LVM_SETTEXTBKCOLOR} 0 ${REF_WINDOW}
  ${EndIf}

  ; Every label on the page - the status line and the heading - is a plain
  ; static, so they are all walked rather than looked up by id. The fill matches
  ; the artwork exactly, which is why that bitmap is a single flat colour: the
  ; status line is rewritten for every file, so it has to erase itself.
  StrCpy $2 0
  ${Do}
    System::Call 'user32::FindWindowExW(p $0, p r2, w "Static", p 0) p .r3'
    ${If} $3 == 0
      ${ExitDo}
    ${EndIf}
    SetCtlColors $3 ${RGB_TEXT} ${RGB_WINDOW}
    StrCpy $2 $3
  ${Loop}

  ; "Show details" belongs to the page rather than to the wizard, so
  ; PaintWizardButtons never reaches it. Same treatment, found by class because
  ; it is the page's only button.
  System::Call 'user32::FindWindowExW(p $0, p 0, w "Button", p 0) p .r7'
  ${If} $7 != 0
    StrCpy $0 $7
    System::Call 'user32::GetWindowTextW(p $0, t .r4, i 128)'
    StrCpy $1 ${REF_BTN2}
    StrCpy $2 ${REF_TEXT}
    StrCpy $3 ${REF_BTN2_EDGE}
    StrCpy $5 $hOverlayDetails
    Call PaintButton
    StrCpy $hOverlayDetails $5
  ${EndIf}

  Call HideWizardChrome
  Call PaintWizardButtons
FunctionEnd

!endif
