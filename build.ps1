param([string]$OutDir = (Join-Path $PSScriptRoot 'build'))
$ErrorActionPreference='Stop'
if (!$env:JAVA_HOME -or !$env:ANDROID_HOME) { throw 'Set JAVA_HOME and ANDROID_HOME first.' }
$javac = Join-Path $env:JAVA_HOME 'bin\javac.exe'
$android = Join-Path $env:ANDROID_HOME 'platforms\android-35\android.jar'
$d8 = Join-Path $env:ANDROID_HOME 'build-tools\35.0.0\d8.bat'
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
function Assert-Exit { if ($LASTEXITCODE -ne 0) { throw "Build failed ($LASTEXITCODE)" } }
New-Item -ItemType Directory -Force -Path $OutDir | Out-Null
Push-Location -LiteralPath $OutDir
try {
    $version='1.0.2535.41'
    $url="https://api.nuget.org/v3-flatcontainer/microsoft.web.webview2/$version/microsoft.web.webview2.$version.nupkg"
    if (!(Test-Path sdk.zip)) {
        Invoke-WebRequest -UseBasicParsing -Uri $url -OutFile sdk.zip
    }
    if ((Get-FileHash sdk.zip -Algorithm SHA256).Hash -ne 'C9C5518E4D7EFA9079AD87BAFB64F3C8E8EDCA0E95D34DF878034B880A7AF56B') {
        throw 'WebView2 SDK checksum mismatch'
    }
    Expand-Archive sdk.zip sdk -Force
    $core='sdk\lib\net462\Microsoft.Web.WebView2.Core.dll'
    $forms='sdk\lib\net462\Microsoft.Web.WebView2.WinForms.dll'
    & $javac --release 8 -encoding UTF-8 -cp $android -d . "$PSScriptRoot\Album.java"
    Assert-Exit
    & $d8 --min-api 27 --lib $android --output . Album.class 'Album$1.class'
    Assert-Exit
    $common = @('/nologo','/codepage:65001','/platform:x64','/optimize+','/r:System.Windows.Forms.dll','/r:System.Drawing.dll')
    & $csc @common /target:library /out:Manager.dll /resource:classes.dex,album "$PSScriptRoot\Album.cs" "$PSScriptRoot\Device.cs"
    Assert-Exit
    & $csc @common /target:winexe /out:NubiaPhoneManager.exe "/r:$core" "/r:$forms" /resource:Manager.dll,manager "/resource:$PSScriptRoot\opening.html,intro" "/resource:$core,Microsoft.Web.WebView2.Core" "/resource:$forms,Microsoft.Web.WebView2.WinForms" /resource:sdk\runtimes\win-x64\native\WebView2Loader.dll,loader "$PSScriptRoot\Startup.cs"
    Assert-Exit
    & $csc @common /target:winexe /out:UsbHelper.exe "$PSScriptRoot\UsbHelper.cs" "$PSScriptRoot\Device.cs"
    Assert-Exit
    & $csc @common /out:Tests.exe "$PSScriptRoot\Tests.cs" "$PSScriptRoot\Device.cs"
    Assert-Exit
    & .\Tests.exe
    Assert-Exit
} finally { Pop-Location }
