# Pripravi slozku Uceni na GitHub.
#
# Nainstaluj Git (https://git-scm.com/download/win) a pak dvojklikni na tento soubor.
# Skript zalozi repozitar, udela prvni commit a vypise, jak ho nahrat na GitHub.

$ErrorActionPreference = "Stop"
$root = $PSScriptRoot
$repoName = "uceni"

# Kdyz je skript spusteny dvojklikem, okno by se hned zavrelo.
# Proto se vsechno spusti znovu v novem okne, ktere zustane otevrene.
if ($Host.Name -eq "ConsoleHost" -and -not $env:UCENI_PUBLISH) {
    $env:UCENI_PUBLISH = "1"
    $args = "-NoProfile -ExecutionPolicy Bypass -File `"$PSCommandPath`""
    Start-Process "powershell.exe" -ArgumentList $args
    exit 0
}

Write-Host ""
Write-Host "  Uceni - priprava pro GitHub"
Write-Host "  ---------------------------"

# 1) Najdi Git - casto neni v PATH, ale je nainstalovany v Program Files.
$gitPath = $null
$candidate = Get-Command git.exe -ErrorAction SilentlyContinue
if ($candidate -ne $null) { $gitPath = $candidate.Source }
if ($gitPath -eq $null) {
    $places = @(
        "C:\Program Files\Git\cmd\git.exe",
        "C:\Program Files (x86)\Git\cmd\git.exe",
        "$env:LOCALAPPDATA\Programs\Git\cmd\git.exe"
    )
    foreach ($p in $places) {
        if (Test-Path $p) { $gitPath = $p; break }
    }
}
if ($gitPath -eq $null) {
    Write-Host ""
    Write-Host "  Git neni nainstalovany." -ForegroundColor Yellow
    Write-Host "  Nainstaluj ho z https://git-scm.com/download/win a spust tento soubor znovu."
    Write-Host ""
    Read-Host "  Stiskni Enter"
    exit 1
}
Write-Host ("  Git: " + $gitPath)

# 2) Uzivatelske jmeno (jen prvni spusteni).
$user = Read-Host "  Tve uzivatelske jmeno na GitHubu (napr. markiks)"

# 3) Nastaveni jmena, pokud jeste neni.
$name = & $gitPath config --global user.name 2>$null
if ([string]::IsNullOrWhiteSpace($name)) {
    & $gitPath config --global user.name $user | Out-Null
}
$email = & $gitPath config --global user.email 2>$null
if ([string]::IsNullOrWhiteSpace($email)) {
    & $gitPath config --global user.email "$user@users.noreply.github.com" | Out-Null
}

# 4) Repozitar (pokud jeste neni).
if (-not (Test-Path (Join-Path $root ".git"))) {
    & $gitPath init --initial-branch=main $root | Out-Null
    Write-Host "  Repozitar zalozen."
}

# 5) Commit.
Push-Location $root
try {
    & $gitPath add -A
    $hasChange = & $gitPath status --porcelain
    if ([string]::IsNullOrWhiteSpace($hasChange)) {
        Write-Host "  Zadne nove zmeny k ulozeni."
    } else {
        & $gitPath -c user.name=$user -c user.email="$user@users.noreply.github.com" commit -m "Uceni: aplikace pro cestinu, chemii a matematiku"
        Write-Host "  Zmeny ulozeny."
    }
    $branch = & $gitPath rev-parse --abbrev-ref HEAD

    Write-Host ""
    Write-Host "  Hotovo. Ted na GitHubu:"
    Write-Host "  1) Zaloz novy VEREJNY repozitar nazvany '$repoName' (bez README)."
    Write-Host "  2) V teto slozce spust tento prikaz:"
    Write-Host ""
    Write-Host ("     git remote add origin https://github.com/$user/$repoName.git") -ForegroundColor Cyan
    Write-Host ("     git push -u origin $branch") -ForegroundColor Cyan
    Write-Host ""
    Write-Host "  Aplikaci pak kdokoliv spusti dvojklikem na start.vbs."
} catch {
    Write-Host ""
    Write-Host ("  Chyba: " + $_.Exception.Message) -ForegroundColor Red
} finally {
    Pop-Location
}
Read-Host "  Stiskni Enter"
