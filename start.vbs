' Spusti aplikaci Uceni bez okna prikazoveho radku.
' Okno aplikace se sklada v PowerShellu (Add-Type), takze zadny vlastni
' .exe ani .dll nevznika a Smart App Control ho neblokuje.
'
' Dvojklik na tento soubor spusti aplikaci. Diky "0" na konci je PowerShell
' skryty, takze uzivatel vidi jen okno aplikace.
Option Explicit

Dim fso, shell, root, target
Set fso = CreateObject("Scripting.FileSystemObject")
Set shell = CreateObject("WScript.Shell")

root = fso.GetParentFolderName(WScript.ScriptFullName)
target = root & "\run.ps1"

If Not fso.FileExists(target) Then
    MsgBox "Chybi soubor run.ps1 ve stejne slozce jako start.vbs.", 48, "Uceni"
    WScript.Quit 1
End If

shell.Run "powershell.exe -NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File """ & target & """", 0, False
