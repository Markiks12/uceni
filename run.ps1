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
    "using System.Data;"
)
$fileLines = @()
foreach ($name in @("StartForm.cs", "Lessons.cs", "CzechLessons.cs", "ChemistryLessons.cs", "MathLessons.cs", "DrawingPad.cs", "DrawWindow.cs", "StepStudy.cs", "StepStudyScreen.cs", "StepContent.cs", "CzechStepContent.cs", "ChemistryStepContent.cs", "MathStepContent.cs", "PhysicsLessons.cs", "PhysicsStepContent.cs", "SaltStudy.cs", "SaltStepContent.cs", "Rewards.cs", "DevTools.cs")) {
    $path = Join-Path $PSScriptRoot (Join-Path "UceniApp" $name)
    $fileLines += [System.IO.File]::ReadAllLines($path) | Where-Object { $_ -notmatch '^\s*using .*;$' }
}
$source = ($usings + $fileLines) -join "`r`n"
Add-Type -TypeDefinition $source -ReferencedAssemblies System.Windows.Forms, System.Drawing, System.Data

$form = New-Object StartForm
$form.WindowState = "Maximized"

# Pomocne funkce pro -Screenshots: ulozi obrazovku do PNG a udela kliknuti.
function Save-Screen($control, $file) {
    $bmp = [System.Drawing.Bitmap]::new($control.Width, $control.Height)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $rect = [System.Drawing.Rectangle]::new(0, 0, $control.Width, $control.Height)
    $pe = [System.Windows.Forms.PaintEventArgs]::new($g, $rect)
    $control.GetType().GetMethod("OnPaintBackground", $flags).Invoke($control, [object[]]@($pe)) | Out-Null
    $control.GetType().GetMethod("OnPaint", $flags).Invoke($control, [object[]]@($pe)) | Out-Null
    $bmp.Save($file, [System.Drawing.Imaging.ImageFormat]::Png)
    $bmp.Dispose()
    $g.Dispose()
}

function Click-Screen($screen, $rect) {
    $point = [System.Drawing.Point]::new($rect.X + [int]($rect.Width / 2), $rect.Y + [int]($rect.Height / 2))
    $type = $screen.GetType()
    $type.GetMethod("OnMouseDown", $flags).Invoke($screen, [object[]]@([System.Windows.Forms.MouseEventArgs]::new([System.Windows.Forms.MouseButtons]::Left, 1, $point.X, $point.Y, 0))) | Out-Null
    $type.GetMethod("OnMouseUp", $flags).Invoke($screen, [object[]]@([System.Windows.Forms.MouseEventArgs]::new([System.Windows.Forms.MouseButtons]::Left, 1, $point.X, $point.Y, 0))) | Out-Null
}

$flags = [System.Reflection.BindingFlags]"NonPublic,Instance"

# -Screenshots: misto bezne prace jen overi a ulozi vsechny obrazovky do slozky screenshots.
if ($Screenshots) {
    $dir = Join-Path $PSScriptRoot "screenshots"
    New-Item -ItemType Directory -Force $dir | Out-Null

    $form.Show()
    [System.Windows.Forms.Application]::DoEvents()

    # 1) Uvodni obrazovka s predmety (bez tlacitka Zpet).
    $start = $form.Controls[0]
    Save-Screen $start (Join-Path $dir "01-start.png")

    # 2) Cesky jazyk - kliknuti na kartu "Cesky jazyk".
    Click-Screen $start ([DevTools]::Call($start, "CardBounds", 0))
    $topics = $form.Controls[0]
    Save-Screen $topics (Join-Path $dir "02-cesky.png")

    # 3) Pravopis i/y - ucebni stranka s pravidly a tlacitkem Vyzkouset.
    Click-Screen $topics ([DevTools]::Call($topics, "TileBounds", 0))
    $info = $form.Controls[0]
    Save-Screen $info (Join-Path $dir "03-pravopis-info.png")
    "pravopis info: " + $info.GetType().Name

    # 4) Vyzkouset -> test, prvni otazka.
    Click-Screen $info ([DevTools]::Call($info, "StartButtonRect", $info.Width))
    $quiz = $form.Controls[0]
    Save-Screen $quiz (Join-Path $dir "04-test-otazka.png")
    "test: " + $quiz.GetType().Name + ", pocet otazek = " + $quiz.Questions.Length

    # 5) Spatna odpoved -> vysvetleni (najdi prvni chybnou variantu).
    $q = $quiz.Questions[0]
    $wrong = 0
    for ($k = 0; $k -lt $q.Options.Length; $k++) { if ($k -ne $q.Correct) { $wrong = $k; break } }
    Click-Screen $quiz ([DevTools]::Call($quiz, "AnswerRect", $wrong))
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
    Save-Screen $quiz (Join-Path $dir "06-test-vysledek.png")
    "vysledek: " + $quiz.CorrectCount() + "/" + $quiz.Questions.Length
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
