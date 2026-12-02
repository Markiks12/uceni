# Spusti aplikaci Uceni na celou obrazovku (jako F11), okno je maximalizovane.
# Okno se sklada primo v PowerShellu (Add-Type), takze se nespousti zadny
# vlastni .exe ani .dll - to resi blokovani neznamych souboru Smart App Control.
#
# Vsechny obrazovky se oteviraji ve stejnem okne. Tlacitko "Zpet" vlevo
# nahore (nebo tlacitko Zpet na mysi / Alt+sipka vlevo) vraci na predchozi obrazovku.
# Na uvodni obrazovce tlacitko Zpet neni, protoze neni kam se vracet.

param([switch]$Screenshots)

$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing
Add-Type -Path "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Data.dll"

# Oba soubory se spoji do jednoho typu. PowerShell sklada kazdy soubor zvlast,
# takze obrazovky z DevTools.cs by jinak nemohly volat obrazovky ze StartForm.cs.
$usings = @(
    "using System;",
    "using System.Collections.Generic;",
    "using System.Drawing;",
    "using System.Drawing.Drawing2D;",
    "using System.Drawing.Text;",
    "using System.Drawing.Imaging;",
    "using System.Windows.Forms;",
    "using System.Data;",
    "using System.IO;"
)
$fileLines = @()
foreach ($name in @("StartForm.cs", "Lessons.cs", "CzechLessons.cs", "ChemistryLessons.cs", "MathLessons.cs", "DrawingPad.cs", "DrawWindow.cs", "StepStudy.cs", "StepStudyScreen.cs", "StepContent.cs", "CzechStepContent.cs", "ChemistryStepContent.cs", "MathStepContent.cs", "PhysicsLessons.cs", "PhysicsStepContent.cs", "HistoryLessons.cs", "HistoryStepContent.cs", "GeographyLessons.cs", "GeographyStepContent.cs", "Settings.cs", "SettingsOverlay.cs", "SaltStudy.cs", "SaltStepContent.cs", "Rewards.cs", "DevTools.cs")) {
    $path = Join-Path $PSScriptRoot (Join-Path "UceniApp" $name)
    $fileLines += [System.IO.File]::ReadAllLines($path) | Where-Object { $_ -notmatch '^\s*using .*;$' }
}
$source = ($usings + $fileLines) -join "`r`n"
Add-Type -TypeDefinition $source -ReferencedAssemblies System.Windows.Forms, System.Drawing, System.Data

$form = New-Object StartForm
$form.WindowState = "Maximized"

# Pomocne funkce pro -Screenshots: ulozi obrazovku do PNG a udela kliknuti.
function Save-Screen($control, $file) {
    Write-Host ("snimek " + [IO.Path]::GetFileName($file) + " z " + $control.GetType().Name)
    # Rozvrzeni a prekresleni okna pred snimkem (novy panel nastaveni jeste nema svou plochu).
    $form.PerformLayout()
    [System.Windows.Forms.Application]::DoEvents()
    $form.Update()
    # Snimek celeho okna vcetne panelu nastaveni, ktery je nad obrazovkou.
    $bmp = [System.Drawing.Bitmap]::new($form.Width, $form.Height)
    $form.DrawToBitmap($bmp, [System.Drawing.Rectangle]::new(0, 0, $form.Width, $form.Height))
    $bmp.Save($file, [System.Drawing.Imaging.ImageFormat]::Png)
    $bmp.Dispose()
}

function Click-Screen($screen, $rect) {
    $point = [System.Drawing.Point]::new($rect.X + [int]($rect.Width / 2), $rect.Y + [int]($rect.Height / 2))
    $type = $screen.GetType()
    $type.GetMethod("OnMouseDown", $flags).Invoke($screen, [object[]]@([System.Windows.Forms.MouseEventArgs]::new([System.Windows.Forms.MouseButtons]::Left, 1, $point.X, $point.Y, 0))) | Out-Null
    $type.GetMethod("OnMouseUp", $flags).Invoke($screen, [object[]]@([System.Windows.Forms.MouseEventArgs]::new([System.Windows.Forms.MouseButtons]::Left, 1, $point.X, $point.Y, 0))) | Out-Null
    [System.Windows.Forms.Application]::DoEvents()
}

$flags = [System.Reflection.BindingFlags]"NonPublic,Instance"

function Show-Step($text) {
    Write-Host $text -NoNewline
    Write-Host ""
}

function Get-Current-Screen {
    return [DevTools]::ScreenOf($form)
}

# Zpet az na uvodni obrazovku - bez cyklu, aby chyba nezpůsobila nekonecne opakovani.
function Back-To-Start {
    for ($k = 0; $k -lt 30; $k++) {
        $cur = Get-Current-Screen
        if ($null -eq $cur) { return $false }
        if ($cur.GetType().Name -eq "StartScreen") { return $true }
        Click-Screen $cur ([AppScreen]::BackButtonRect())
    }
    return $false
}

# -Screenshots: misto bezne prace jen overi a ulozi vsechny obrazovky do slozky screenshots.
if ($Screenshots) {
    $dir = Join-Path $PSScriptRoot "screenshots"
    New-Item -ItemType Directory -Force $dir | Out-Null

    $form.Show()
    [System.Windows.Forms.Application]::DoEvents()

    # 1) Uvodni obrazovka s predmety (bez tlacitka Zpet).
    $start = [DevTools]::ScreenOf($form)
    Save-Screen $start (Join-Path $dir "01-start.png")

    # 2) Cesky jazyk - kliknuti na kartu "Cesky jazyk".
    Click-Screen $start ([DevTools]::Call($start, "CardBounds", 0))
    $topics = [DevTools]::ScreenOf($form)
    Save-Screen $topics (Join-Path $dir "02-cesky.png")

    # 3) Pravopis i/y - ucebni stranka s pravidly a tlacitkem Vyzkouset.
    Click-Screen $topics ([DevTools]::Call($topics, "TileBounds", 0))
    $info = [DevTools]::ScreenOf($form)
    Save-Screen $info (Join-Path $dir "03-pravopis-info.png")
    "pravopis info: " + $info.GetType().Name

    # 4) Vyzkouset -> test, prvni otazka.
    Click-Screen $info ([DevTools]::Call($info, "StartButtonRect", $info.Width))
    $quiz = [DevTools]::ScreenOf($form)
    $quiz.StopAnimations()
    [System.Windows.Forms.Application]::DoEvents()
    Save-Screen $quiz (Join-Path $dir "04-test-otazka.png")
    "test: " + $quiz.GetType().Name + ", pocet otazek = " + $quiz.Questions.Length

    # 5) Spatna odpoved -> vysvetleni (najdi prvni chybnou variantu).
    $q = $quiz.Questions[0]
    $wrong = 0
    for ($k = 0; $k -lt $q.Options.Length; $k++) { if ($k -ne $q.Correct) { $wrong = $k; break } }
    Click-Screen $quiz ([DevTools]::Call($quiz, "AnswerRect", $wrong))
    [System.Windows.Forms.Application]::DoEvents()
    Save-Screen $quiz (Join-Path $dir "05-test-vysvetleni.png")

    # 6) Odpovedet vsechno a zobrazit vysledek.
    for ($n = 0; $n -lt 20; $n++) {
        if ($quiz.GetType().GetProperty("IsFinished").GetValue($quiz)) { break }
        $qq = $quiz.Questions[$quiz.Index]
        if (-not $quiz.IsAnswered) {
            Click-Screen $quiz ([DevTools]::Call($quiz, "AnswerRect", $qq.Correct))
        }
        Click-Screen $quiz ([DevTools]::Run($quiz, "FeedbackButtonRect"))
    }
    [System.Windows.Forms.Application]::DoEvents()
    Save-Screen $quiz (Join-Path $dir "06-test-vysledek.png")
    "vysledek: " + $quiz.CorrectCount() + "/" + $quiz.Questions.Length

    Show-Step "krok 7: zpet na uvod"
    # 7) Zpet na uvodni obrazovku -> nastaveni (ozubene kolecko vpravo nahore).
    if (-not (Back-To-Start)) {
        throw "Zpet na uvodni obrazovku se nepovedlo."
    }
    Show-Step "krok 8: kolecko"
    Click-Screen $start ([AppScreen]::SettingsButtonRect($start.Width))
    [System.Windows.Forms.Application]::DoEvents()
    Show-Step "krok 9: snimek nastaveni"
    [DevTools]::SnapSettings($form, $start, (Join-Path $dir "07-nastaveni.png"))

    # 8) Tmavy rezim v nastaveni.
    Show-Step "krok 10: tmavy rezim"
    [DevTools]::SetDarkInPanel($form, $true) | Out-Null
    [DevTools]::SnapSettings($form, $start, (Join-Path $dir "08-nastaveni-tmavy.png"))

    # 9) Uvodni obrazovka v tmavem rezimu.
    Show-Step "krok 11: start tmavy"
    [DevTools]::ClosePanelOf($form) | Out-Null
    $start.Invalidate()
    [System.Windows.Forms.Application]::DoEvents()
    Save-Screen $start (Join-Path $dir "09-start-tmavy.png")
    Show-Step "krok 12: zpet do svetla"
    [DevTools]::SetDarkInPanel($form, $false) | Out-Null
    [DevTools]::ClosePanelOf($form) | Out-Null
    $start.Invalidate()

    # 10) Dejepis - karta a vyber okruhu.
    Show-Step "krok 13: dejepis"
    Click-Screen $start ([DevTools]::Call($start, "CardBounds", 4))
    $hist = [DevTools]::ScreenOf($form)
    Save-Screen $hist (Join-Path $dir "10-dejepis.png")

    # 11) Dejepis - ucebni stranka a uceni krok za krokem.
    Show-Step "krok 14: dejepis info"
    Click-Screen $hist ([DevTools]::Call($hist, "TileBounds", 0))
    $histInfo = [DevTools]::ScreenOf($form)
    Save-Screen $histInfo (Join-Path $dir "11-dejepis-info.png")
    Show-Step "krok 15: dejepis uceni"
    Click-Screen $histInfo ([DevTools]::Call($histInfo, "StudyButtonRect", $histInfo.Width))
    $histStudy = [DevTools]::ScreenOf($form)
    [System.Windows.Forms.Application]::DoEvents()
    Save-Screen $histStudy (Join-Path $dir "12-dejepis-uceni.png")

    # 12) Zpet na uvodni obrazovku -> zemepis.
    Show-Step "krok 16: zpet na uvod"
    if (-not (Back-To-Start)) {
        throw "Zpet na uvodni obrazovku se nepovedlo."
    }
    Show-Step "krok 17: zemepis"
    Click-Screen $start ([DevTools]::Call($start, "CardBounds", 5))
    $geo = [DevTools]::ScreenOf($form)
    Save-Screen $geo (Join-Path $dir "13-zemepis.png")
    Show-Step "krok 18: zemepis info"
    Click-Screen $geo ([DevTools]::Call($geo, "TileBounds", 0))
    $geoInfo = [DevTools]::ScreenOf($form)
    Save-Screen $geoInfo (Join-Path $dir "14-zemepis-info.png")

    Write-Host "Ulozeno do $dir"
    $form.Close()
    exit 0
}

# Zavreni pres Esc nebo prechod F11.
$form.KeyPreview = $true
$form.Add_KeyDown({
    param($sender, $eventArgs)
    if ($eventArgs.KeyCode -eq [System.Windows.Forms.Keys]::Escape) {
        $sender.Close()
    }
    elseif ($eventArgs.KeyCode -eq [System.Windows.Forms.Keys]::F11) {
        if ($sender.WindowState -eq [System.Windows.Forms.FormWindowState]::Maximized) {
            $sender.WindowState = [System.Windows.Forms.FormWindowState]::Normal
        } else {
            $sender.WindowState = [System.Windows.Forms.FormWindowState]::Maximized
        }
    }
})

$timer = New-Object System.Windows.Forms.Timer
$timer.Interval = 200
$timer.Add_Tick({
    param($sender, $eventArgs)
    if ([System.Windows.Forms.Application]::OpenForms.Count -eq 0) {
        $sender.Stop()
        [System.Windows.Forms.Application]::Exit()
    }
})

$timer.Start()
[System.Windows.Forms.Application]::Run($form)
