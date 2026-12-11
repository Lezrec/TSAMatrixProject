$ErrorActionPreference = 'Stop'

$tfAsm  = [System.Reflection.Assembly]::LoadFile((Join-Path $PSScriptRoot 'packages\MSTest.TestFramework.1.1.18\lib\net45\Microsoft.VisualStudio.TestPlatform.TestFramework.dll'))
$tfeAsm = [System.Reflection.Assembly]::LoadFile((Join-Path $PSScriptRoot 'packages\MSTest.TestFramework.1.1.18\lib\net45\Microsoft.VisualStudio.TestPlatform.TestFramework.Extensions.dll'))
$libAsm = [System.Reflection.Assembly]::LoadFile((Join-Path $PSScriptRoot 'TSAMatrixProject\bin\Debug\TSAMatrixProject.dll'))
$asm    = [System.Reflection.Assembly]::LoadFile((Join-Path $PSScriptRoot 'UnitTests\bin\Debug\UnitTests.dll'))

$methAttr   = $tfAsm.GetType('Microsoft.VisualStudio.TestTools.UnitTesting.TestMethodAttribute')
$classAttr  = $tfAsm.GetType('Microsoft.VisualStudio.TestTools.UnitTesting.TestClassAttribute')
$failExType = $tfAsm.GetType('Microsoft.VisualStudio.TestTools.UnitTesting.AssertFailedException')

$types = @($asm.GetTypes() | Where-Object { @($_.GetCustomAttributes($false)) | Where-Object { $_ -is $classAttr } })

$pass = 0; $fail = 0
foreach ($type in $types) {
    $methods = @($type.GetMethods() | Where-Object { @($_.GetCustomAttributes($false)) | Where-Object { $_ -is $methAttr } })
    foreach ($m in $methods) {
        $instance = [System.Activator]::CreateInstance($type)
        try {
            $m.Invoke($instance, @()) | Out-Null
            Write-Host "PASS  $($type.Name).$($m.Name)"
            $pass++
        } catch {
            $ex = $_.Exception.InnerException
            if ($null -eq $ex) { $ex = $_.Exception }
            if ($failExType -ne $null -and $ex.GetType().FullName -eq $failExType.FullName) {
                Write-Host "FAIL  $($type.Name).$($m.Name): $($ex.Message)"
            } else {
                Write-Host "ERROR $($type.Name).$($m.Name): $($ex.GetType().Name): $($ex.Message)"
            }
            $fail++
        }
    }
}

Write-Host ""
Write-Host "Total: $($methods.Count)  Passed: $pass  Failed: $fail"
if ($fail -gt 0) { exit 1 }
