# Snimky obrazovek: uvodni obrazovka, cestina, chemie, ucebni stranka, test,
# vysvetleni a vysledek. Vse se vykresluje do PNG bez spusteni okna.
param([string]$Out)

$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing
Add-Type -Path "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Data.dll"

$app = "C:\Users\Markiks\VS veci\UceniApp"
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
    $fileLines += [System.IO.File]::ReadAllLines((Join-Path $app $name)) | Where-Object { $_ -notmatch '^\s*using .*;$' }
}
$source = ($usings + $fileLines) -join "`r`n"
Add-Type -TypeDefinition $source -ReferencedAssemblies System.Windows.Forms, System.Drawing, System.Data

if (-not $Out) { $Out = Join-Path $PSScriptRoot "screenshots" }
New-Item -ItemType Directory -Force $Out | Out-Null

$flags = [System.Reflection.BindingFlags]"NonPublic,Instance"
$form = New-Object StartForm
$form.WindowState = "Maximized"
$form.Show()
[System.Windows.Forms.Application]::DoEvents()

function Get-Rect($o, $method) {
    # Precti obdelnik z metody, ktera bere sirku (metody jsou navrzene pro testy).
    $width = $o.Width
    return $o.GetType().GetMethod($method, $flags).Invoke($o, [object[]]@($width))
}

function Get-Rect2($o, $method, $argument) {
    # Precti obdelnik z metody, ktera bere index (AnswerRect, TileBounds, CardBounds).
    $width = $o.Width
    return $o.GetType().GetMethod($method, $flags).Invoke($o, [object[]]@($argument, $width))
}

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
    Write-Host ("  ulozeno " + (Split-Path $file -Leaf))
}

function Click-Point($screen, $x, $y) {
    if ($null -eq $screen) { Write-Host "  (obrazovka uz je jina - kliknuti preskoceno)"; return }
    if ($screen.IsDisposed) { Write-Host "  (obrazovka uz je zavrena - kliknuti preskoceno)"; return }
    $type = $screen.GetType()
    try { $type.GetMethod("OnMouseDown", $flags).Invoke($screen, [object[]]@([System.Windows.Forms.MouseEventArgs]::new([System.Windows.Forms.MouseButtons]::Left, 1, $x, $y, 0))) | Out-Null } catch { Write-Host ("  CHYBA OnMouseDown: " + $_.Exception.InnerException.Message) }
    try { $type.GetMethod("OnMouseUp", $flags).Invoke($screen, [object[]]@([System.Windows.Forms.MouseEventArgs]::new([System.Windows.Forms.MouseButtons]::Left, 1, $x, $y, 0))) | Out-Null } catch { Write-Host ("  CHYBA OnMouseUp: " + $_.Exception.InnerException.Message) }
}

function Click-Screen($screen, $rect) {
    if ($null -eq $screen) { Write-Host "  (obrazovka uz je jina - kliknuti preskoceno)"; return }
    if ($screen.IsDisposed) { Write-Host "  (obrazovka uz je zavrena - kliknuti preskoceno)"; return }
    Write-Host ("  klik na " + $screen.GetType().Name + " na " + $rect.ToString())
    $point = [System.Drawing.Point]::new($rect.X + [int]($rect.Width / 2), $rect.Y + [int]($rect.Height / 2))
    $type = $screen.GetType()
    try { $type.GetMethod("OnMouseDown", $flags).Invoke($screen, [object[]]@([System.Windows.Forms.MouseEventArgs]::new([System.Windows.Forms.MouseButtons]::Left, 1, $point.X, $point.Y, 0))) | Out-Null } catch { Write-Host ("  CHYBA OnMouseDown: " + $_.Exception.InnerException.Message) }
    try { $type.GetMethod("OnMouseUp", $flags).Invoke($screen, [object[]]@([System.Windows.Forms.MouseEventArgs]::new([System.Windows.Forms.MouseButtons]::Left, 1, $point.X, $point.Y, 0))) | Out-Null } catch { Write-Host ("  CHYBA OnMouseUp: " + $_.Exception.InnerException.Message) }
}

$start = [DevTools]::ScreenOf($form)
Save-Screen $start (Join-Path $Out "01-start.png")

# Cestina - kliknuti na kartu predmetu, prvni okruh.
Click-Screen $start ([DevTools]::Call($start, "CardBounds", 0))
$topics = [DevTools]::ScreenOf($form)
Save-Screen $topics (Join-Path $Out "02-cesky.png")

Click-Screen $topics ([DevTools]::Call($topics, "TileBounds", 0))
$info = [DevTools]::ScreenOf($form)
Save-Screen $info (Join-Path $Out "03-pravopis-info.png")

# Plocha na kresleni ma kazdy okruh - ukazeme ji s nakreslenou carou
# a pak zvetsenou pres celou obrazovku.
$padField = $info.GetType().GetField("_pad", $flags).GetValue($info)
if ($padField -ne $null) {
    $pad = [DevTools]::Run($info, "PadRect")
    $ink = $padField.InkRect($pad)
    $type = $info.GetType()
    $down = $type.GetMethod("OnMouseDown", $flags)
    $move = $type.GetMethod("OnMouseMove", $flags)
    $up = $type.GetMethod("OnMouseUp", $flags)
    $from = [System.Drawing.Point]::new($ink.X + 30, $ink.Y + 30)
    $to = [System.Drawing.Point]::new($ink.X + 220, $ink.Y + 120)
    $down.Invoke($info, [object[]]@([System.Windows.Forms.MouseEventArgs]::new([System.Windows.Forms.MouseButtons]::Left, 1, $from.X, $from.Y, 0))) | Out-Null
    for ($i = 1; $i -le 8; $i++) {
        $x = $from.X + [int](($to.X - $from.X) * $i / 8)
        $y = $from.Y + [int](($to.Y - $from.Y) * $i / 8)
        $move.Invoke($info, [object[]]@([System.Windows.Forms.MouseEventArgs]::new([System.Windows.Forms.MouseButtons]::Left, 1, $x, $y, 0))) | Out-Null
    }
    $up.Invoke($info, [object[]]@([System.Windows.Forms.MouseEventArgs]::new([System.Windows.Forms.MouseButtons]::Left, 1, $to.X, $to.Y, 0))) | Out-Null
    Save-Screen $info (Join-Path $Out "03a-plocha.png")
    # Velke okno jen na kresleni - ukazka (okno se otevre a zase zavre, aby ho snimek zachytil).
    $big = New-Object DrawWindow($padField, $info.Topic.Top, $info.Topic.Bottom)
    $big.ClientSize = [System.Drawing.Size]::new(1180, 820)
    $big.CreateControl()
    Save-Screen $big (Join-Path $Out "03c-plocha-velka.png")
    $big.Dispose()
}

# Ucit se - krok za krokem se sipkami.
Click-Screen $info ([DevTools]::Call($info, "StudyButtonRect", $info.Width))
$study = [DevTools]::ScreenOf($form)
Write-Host ("  uceni: " + $study.GetType().Name + ", kroku = " + $study.StepCount)
# Odhal dva kroky, aby byly videt sipky a postupne odhalovani.
Click-Screen $study ([DevTools]::Run($study, "NextRect"))
Click-Screen $study ([DevTools]::Run($study, "NextRect"))
Save-Screen $study (Join-Path $Out "03b-uceni-bod.png")
# Zpet na ucebni stranku.
$backRect = [AppScreen]::BackRect
Click-Point $study ($backRect.X + 20) ($backRect.Y + 20)
$info = [DevTools]::ScreenOf($form)

Click-Screen $info ([DevTools]::Call($info, "StartButtonRect", $info.Width))
$quiz = [DevTools]::ScreenOf($form)
$quiz.StopAnimations()
Save-Screen $quiz (Join-Path $Out "04-test-otazka.png")

$q = $quiz.Questions[0]
$wrong = 0
for ($k = 0; $k -lt $q.Options.Length; $k++) {
    if ($k -ne $q.Correct) { $wrong = $k; break }
}
Click-Screen $quiz ([DevTools]::Call($quiz, "AnswerRect", $wrong))
Save-Screen $quiz (Join-Path $Out "05-test-spatne.png")

# Vsechny dalsi odpovedi spravne.
for ($n = 0; $n -lt 40; $n++) {
    if ($quiz.GetType().GetProperty("IsFinished").GetValue($quiz)) { break }
    $qq = $quiz.Questions[$quiz.Index]
    if (-not $quiz.IsAnswered) {
        Click-Screen $quiz ([DevTools]::Call($quiz, "AnswerRect", $qq.Correct))
    }
    Click-Screen $quiz ([DevTools]::Run($quiz, "FeedbackButtonRect"))
}
Save-Screen $quiz (Join-Path $Out "06-test-vysledek.png")
Write-Host ("  vysledek: " + $quiz.CorrectCount() + "/" + $quiz.Questions.Length)

# Zpetne navigovani z vysledku.
Click-Screen $quiz ([AppScreen]::BackRect)
$after = [DevTools]::ScreenOf($form)
Write-Host ("  po Zpet z vysledku: " + $after.GetType().Name)
if ($after.GetType().Name -eq "LessonInfoScreen") {
    Click-Screen $after ([AppScreen]::BackRect)
    $after = [DevTools]::ScreenOf($form)
}
Write-Host ("  po Zpet z okruhu: " + $after.GetType().Name)
Click-Screen $after ([AppScreen]::BackRect)
$after = [DevTools]::ScreenOf($form)
Write-Host ("  po Zpet z predmetu: " + $after.GetType().Name)

# Chemie - druha karta, okruh nazvoslovi soli, test.
Click-Screen $after ([DevTools]::Call($after, "CardBounds", 1))
$chem = [DevTools]::ScreenOf($form)
Write-Host ("  chemie: " + $chem.GetType().Name)
Save-Screen $chem (Join-Path $Out "07-chemie.png")
Click-Screen $chem ([DevTools]::Call($chem, "TileBounds", 5))
$chemInfo = [DevTools]::ScreenOf($form)
Write-Host ("  chemie info: " + $chemInfo.GetType().Name)
Save-Screen $chemInfo (Join-Path $Out "08-chemie-soli-info.png")

# Uceni soli se sipkami - krok za krokem, ukazeme odhalene kroky.
Click-Screen $chemInfo ([DevTools]::Call($chemInfo, "StudyButtonRect", $chemInfo.Width))
$saltStudy = [DevTools]::ScreenOf($form)
Write-Host ("  uceni soli: " + $saltStudy.GetType().Name)
if ($saltStudy.GetType().Name -eq "StepStudyScreen") {
    Click-Screen $saltStudy ([DevTools]::Run($saltStudy, "NextRect"))
    Click-Screen $saltStudy ([DevTools]::Run($saltStudy, "NextRect"))
    Save-Screen $saltStudy (Join-Path $Out "08b-soli-uceni.png")
    $backRect2 = [AppScreen]::BackRect
    Click-Point $saltStudy ($backRect2.X + 20) ($backRect2.Y + 20)
    $chemInfo = [DevTools]::ScreenOf($form)
}

Click-Screen $chemInfo ([DevTools]::Call($chemInfo, "StartButtonRect", $chemInfo.Width))
$chemQuiz = [DevTools]::ScreenOf($form)
$chemQuiz.StopAnimations()
Save-Screen $chemQuiz (Join-Path $Out "09-chemie-test.png")
Write-Host ("  chemie test: " + $chemQuiz.GetType().Name + ", otazek = " + $chemQuiz.Questions.Length)

function Get-ScreenName() {
    $c = [DevTools]::ScreenOf($form)
    if ($null -eq $c) { return "(zadna)" }
    if ($c.IsDisposed) { return "(zavrena)" }
    return $c.GetType().Name
}

# Zpet z testu -> ucebni stranka -> okruhy -> uvodni obrazovka.
$before = Get-ScreenName
Click-Screen ([DevTools]::ScreenOf($form)) ([AppScreen]::BackRect)
Write-Host ("  po Zpet z chemie testu: " + (Get-ScreenName) + " (predtim " + $before + ")")
$before = Get-ScreenName
Click-Screen ([DevTools]::ScreenOf($form)) ([AppScreen]::BackRect)
Write-Host ("  po Zpet z chemie okruhu: " + (Get-ScreenName) + " (predtim " + $before + ")")
$before = Get-ScreenName
Click-Screen ([DevTools]::ScreenOf($form)) ([AppScreen]::BackRect)
Write-Host ("  po Zpet z chemie: " + (Get-ScreenName) + " (predtim " + $before + ")")

# Zpet z uvodni obrazovky nic nedela (Zpet tam neni).
$before = Get-ScreenName
Click-Screen ([DevTools]::ScreenOf($form)) ([AppScreen]::BackRect)
Write-Host ("  klik na Zpet z uvodni: " + (Get-ScreenName) + " (predtim " + $before + ")")

function Draw-Line($screen, $from, $to) {
    $type = $screen.GetType()
    $down = $type.GetMethod("OnMouseDown", $flags)
    $move = $type.GetMethod("OnMouseMove", $flags)
    $up = $type.GetMethod("OnMouseUp", $flags)
    $down.Invoke($screen, [object[]]@([System.Windows.Forms.MouseEventArgs]::new([System.Windows.Forms.MouseButtons]::Left, 1, $from.X, $from.Y, 0))) | Out-Null
    $steps = 10
    for ($i = 1; $i -le $steps; $i++) {
        $x = $from.X + [int](($to.X - $from.X) * $i / $steps)
        $y = $from.Y + [int](($to.Y - $from.Y) * $i / $steps)
        $move.Invoke($screen, [object[]]@([System.Windows.Forms.MouseEventArgs]::new([System.Windows.Forms.MouseButtons]::Left, 1, $x, $y, 0))) | Out-Null
    }
    $up.Invoke($screen, [object[]]@([System.Windows.Forms.MouseEventArgs]::new([System.Windows.Forms.MouseButtons]::Left, 1, $to.X, $to.Y, 0))) | Out-Null
}

# Matematika - treti karta, okruh rovnice, ucebni stranka a test.
$startAgain = [DevTools]::ScreenOf($form)
Click-Screen $startAgain ([DevTools]::Call($startAgain, "CardBounds", 2))
$math = [DevTools]::ScreenOf($form)
Write-Host ("  matematika: " + $math.GetType().Name + ", okruhu = " + $math.Items.Length)
Save-Screen $math (Join-Path $Out "10-matika.png")
Click-Screen $math ([DevTools]::Call($math, "TileBounds", 0))
$mathInfo = [DevTools]::ScreenOf($form)
Write-Host ("  matika info: " + $mathInfo.GetType().Name)

# Na ucebni strance se predvede kresleni vypoctu.
$infoPad = [DevTools]::Run($mathInfo, "PadRect")
Draw-Line $mathInfo ([System.Drawing.Point]::new($infoPad.X + 50, $infoPad.Y + 110)) ([System.Drawing.Point]::new($infoPad.X + $infoPad.Width - 60, $infoPad.Y + 110))
Draw-Line $mathInfo ([System.Drawing.Point]::new($infoPad.X + 80, $infoPad.Y + 170)) ([System.Drawing.Point]::new($infoPad.X + $infoPad.Width - 90, $infoPad.Y + 230))
Save-Screen $mathInfo (Join-Path $Out "11-matika-rovnice-info.png")
Click-Screen $mathInfo ([DevTools]::Call($mathInfo, "StudyButtonRect", $mathInfo.Width))
$mathStudy = [DevTools]::ScreenOf($form)
Write-Host ("  matika uceni: " + $mathStudy.GetType().Name + ", kroku = " + $mathStudy.StepCount)
Click-Screen $mathStudy ([DevTools]::Run($mathStudy, "NextRect"))
Click-Screen $mathStudy ([DevTools]::Run($mathStudy, "NextRect"))
Save-Screen $mathStudy (Join-Path $Out "11b-matika-uceni.png")
$backRect3 = [AppScreen]::BackRect
Click-Point $mathStudy ($backRect3.X + 20) ($backRect3.Y + 20)
$mathInfo = [DevTools]::ScreenOf($form)
Click-Screen $mathInfo ([DevTools]::Call($mathInfo, "StartButtonRect", $mathInfo.Width))
$mathQuiz = [DevTools]::ScreenOf($form)
$mathQuiz.StopAnimations()

# V testu se take predvede kresleni.
$quizPad = [DevTools]::Run($mathQuiz, "PadRect")
Draw-Line $mathQuiz ([System.Drawing.Point]::new($quizPad.X + 60, $quizPad.Y + 80)) ([System.Drawing.Point]::new($quizPad.X + 300, $quizPad.Y + 80))
Draw-Line $mathQuiz ([System.Drawing.Point]::new($quizPad.X + 120, $quizPad.Y + 120)) ([System.Drawing.Point]::new($quizPad.X + 380, $quizPad.Y + 40))
Save-Screen $mathQuiz (Join-Path $Out "12-matika-test.png")
Write-Host ("  matika test: " + $mathQuiz.GetType().Name + ", otazek = " + $mathQuiz.Questions.Length + ", plocha " + $quizPad.ToString())

# Test po odpovedi - plocha je pod vysvetlenim.
$mq = $mathQuiz.Questions[$mathQuiz.Index]
Click-Screen $mathQuiz ([DevTools]::Call($mathQuiz, "AnswerRect", $mq.Correct))
$quizPad2 = [DevTools]::Run($mathQuiz, "PadRect")
Draw-Line $mathQuiz ([System.Drawing.Point]::new($quizPad2.X + 60, $quizPad2.Y + 70)) ([System.Drawing.Point]::new($quizPad2.X + 260, $quizPad2.Y + 70))
Save-Screen $mathQuiz (Join-Path $Out "13-matika-test-odpoved.png")
Write-Host ("  plocha po odpovedi: " + $quizPad2.ToString())

$before = Get-ScreenName
Click-Screen ([DevTools]::ScreenOf($form)) ([AppScreen]::BackRect)
Write-Host ("  po Zpet z matiky testu: " + (Get-ScreenName) + " (predtim " + $before + ")")
$before = Get-ScreenName
Click-Screen ([DevTools]::ScreenOf($form)) ([AppScreen]::BackRect)
Write-Host ("  po Zpet z matiky okruhu: " + (Get-ScreenName) + " (predtim " + $before + ")")
$before = Get-ScreenName
Click-Screen ([DevTools]::ScreenOf($form)) ([AppScreen]::BackRect)
Write-Host ("  po Zpet z matiky: " + (Get-ScreenName) + " (predtim " + $before + ")")

# Fyzika - ctvrta karta, okruh pohyb a sila, ucebni stranka, uceni a test.
$startAgain = [DevTools]::ScreenOf($form)
Click-Screen $startAgain ([DevTools]::Call($startAgain, "CardBounds", 3))
$phys = [DevTools]::ScreenOf($form)
Write-Host ("  fyzika: " + $phys.GetType().Name + ", okruhu = " + $phys.Items.Length)
Save-Screen $phys (Join-Path $Out "14-fyzika.png")
Click-Screen $phys ([DevTools]::Call($phys, "TileBounds", 0))
$physInfo = [DevTools]::ScreenOf($form)
Write-Host ("  fyzika info: " + $physInfo.GetType().Name)
$physPad = [DevTools]::Run($physInfo, "PadRect")
Draw-Line $physInfo ([System.Drawing.Point]::new($physPad.X + 40, $physPad.Y + 90)) ([System.Drawing.Point]::new($physPad.X + $physPad.Width - 50, $physPad.Y + 90))
Draw-Line $physInfo ([System.Drawing.Point]::new($physPad.X + 70, $physPad.Y + 160)) ([System.Drawing.Point]::new($physPad.X + 260, $physPad.Y + 200))
Save-Screen $physInfo (Join-Path $Out "15-fyzika-pohyb-info.png")
Click-Screen $physInfo ([DevTools]::Call($physInfo, "StudyButtonRect", $physInfo.Width))
$physStudy = [DevTools]::ScreenOf($form)
Write-Host ("  fyzika uceni: " + $physStudy.GetType().Name + ", kroku = " + $physStudy.StepCount)
Click-Screen $physStudy ([DevTools]::Run($physStudy, "NextRect"))
Click-Screen $physStudy ([DevTools]::Run($physStudy, "NextRect"))
Save-Screen $physStudy (Join-Path $Out "15b-fyzika-uceni.png")
Click-Point $physStudy ($backRect3.X + 20) ($backRect3.Y + 20)
$physInfo = [DevTools]::ScreenOf($form)
Click-Screen $physInfo ([DevTools]::Call($physInfo, "StartButtonRect", $physInfo.Width))
$physQuiz = [DevTools]::ScreenOf($form)
$physQuiz.StopAnimations()
$physQuizPad = [DevTools]::Run($physQuiz, "PadRect")
Draw-Line $physQuiz ([System.Drawing.Point]::new($physQuizPad.X + 60, $physQuizPad.Y + 70)) ([System.Drawing.Point]::new($physQuizPad.X + 320, $physQuizPad.Y + 70))
Draw-Line $physQuiz ([System.Drawing.Point]::new($physQuizPad.X + 140, $physQuizPad.Y + 120)) ([System.Drawing.Point]::new($physQuizPad.X + 400, $physQuizPad.Y + 40))
Save-Screen $physQuiz (Join-Path $Out "16-fyzika-test.png")
Write-Host ("  fyzika test: " + $physQuiz.GetType().Name + ", otazek = " + $physQuiz.Questions.Length + ", plocha " + $physQuizPad.ToString())
$pq = $physQuiz.Questions[$physQuiz.Index]
Click-Screen $physQuiz ([DevTools]::Call($physQuiz, "AnswerRect", $pq.Correct))
Save-Screen $physQuiz (Join-Path $Out "16b-fyzika-test-odpoved.png")

$form.Close()
Write-Host ("Hotovo: " + $Out)