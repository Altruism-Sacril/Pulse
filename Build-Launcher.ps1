# Windows x64, .NET SDK 10 and the built-in .NET Framework 4.x compiler.
param([string]$OutDir=(Join-Path $PSScriptRoot 'dist'), [switch]$Tests, [string]$PreviousAddon, [string]$LazerDir=(Join-Path $env:LOCALAPPDATA 'osulazer\current'))
$ErrorActionPreference='Stop'
$project=Join-Path $PSScriptRoot 'Addon\Pulse.csproj'
$addon=Join-Path $PSScriptRoot 'Addon\bin\Release\net10.0\osu.Game.Rulesets.Pulse.dll'
& dotnet build $project -c Release "-p:LazerDir=$LazerDir" --configfile "$PSScriptRoot\NuGet.Config" --nologo -v:q
if($LASTEXITCODE -or !(Test-Path -LiteralPath $addon)){throw 'Build of the Pulse add-on failed.'}
$fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$csc=Join-Path $fx 'csc.exe'
if (!(Test-Path -LiteralPath $csc)) {throw 'The Windows .NET Framework 4.x x64 compiler is required.'}
[IO.Directory]::CreateDirectory($OutDir) | Out-Null
$out=(Resolve-Path -LiteralPath $OutDir).Path

# A small vector pulse rendered at several native icon sizes. No game assets.
Add-Type -AssemblyName System.Drawing
$icon=Join-Path $out 'Pulse.ico'
$writer=[IO.BinaryWriter]::new([IO.File]::Create($icon))
$images=[Collections.Generic.List[byte[]]]::new()
try {
    $sizes=16,24,32,48,64,128,256
    $writer.Write([uint16]0); $writer.Write([uint16]1); $writer.Write([uint16]$sizes.Length)
    $position=6+16*$sizes.Length
    foreach($size in $sizes){
        $bitmap=[Drawing.Bitmap]::new($size,$size)
        $g=[Drawing.Graphics]::FromImage($bitmap)
        $surface=[Drawing.Drawing2D.GraphicsPath]::new()
        $brush=[Drawing.SolidBrush]::new([Drawing.Color]::FromArgb(104,226,194))
        $pen=[Drawing.Pen]::new([Drawing.Color]::FromArgb(16,42,39),7.4)
        $bytes=[IO.MemoryStream]::new()
        try {
            $g.SmoothingMode=[Drawing.Drawing2D.SmoothingMode]::AntiAlias
            $g.ScaleTransform($size/100.0,$size/100.0)
            $surface.AddArc(2,2,46,46,180,90); $surface.AddArc(52,2,46,46,270,90)
            $surface.AddArc(52,52,46,46,0,90); $surface.AddArc(2,52,46,46,90,90); $surface.CloseFigure()
            $g.FillPath($brush,$surface)
            $pen.StartCap=$pen.EndCap=[Drawing.Drawing2D.LineCap]::Round
            $pen.LineJoin=[Drawing.Drawing2D.LineJoin]::Round
            $g.DrawLines($pen,[Drawing.Point[]]@([Drawing.Point]::new(16,51),[Drawing.Point]::new(32,51),[Drawing.Point]::new(42,23),[Drawing.Point]::new(58,77),[Drawing.Point]::new(68,51),[Drawing.Point]::new(84,51)))
            $bitmap.Save($bytes,[Drawing.Imaging.ImageFormat]::Png)
            $png=$bytes.ToArray()
            $images.Add($png)
            $writer.Write([byte]($size%256)); $writer.Write([byte]($size%256)); $writer.Write([uint16]0)
            $writer.Write([uint16]1); $writer.Write([uint16]32)
            $writer.Write([int]$png.Length); $writer.Write([int]$position)
            $position+=$png.Length
        } finally { $g.Dispose();$bitmap.Dispose();$pen.Dispose();$brush.Dispose();$surface.Dispose();$bytes.Dispose() }
    }
    foreach($png in $images){$writer.Write([byte[]]$png)}
} finally { $writer.Dispose() }
$refs=@('mscorlib.dll','System.dll','System.Core.dll','System.Xaml.dll','System.Xml.dll','WPF\WindowsBase.dll','WPF\PresentationCore.dll','WPF\PresentationFramework.dll')
$argsList=@('/nologo','/noconfig','/nostdlib+','/platform:x64','/optimize+','/codepage:65001','/warnaserror+',"/win32icon:$icon","/win32manifest:$PSScriptRoot\Launcher\Pulse.manifest","/resource:$PSScriptRoot\Launcher\Main.xaml,Pulse.Main.xaml","/resource:$addon,osu.Game.Rulesets.Pulse.dll","/resource:$PSScriptRoot\THIRD-PARTY-NOTICES.md,Pulse.Notices.md")
foreach($ref in $refs){$argsList+="/reference:$fx\$ref"}
$source=@("$PSScriptRoot\Launcher\Main.cs","$PSScriptRoot\Launcher\Clients.cs","$PSScriptRoot\Launcher\Profile.cs","$PSScriptRoot\Shared\Rates.cs","$PSScriptRoot\Shared\Language.cs","$PSScriptRoot\Launcher\Words.cs")
& $csc @argsList '/target:winexe' "/out:$out\Pulse.exe" @source
if ($LASTEXITCODE) {throw 'Pulse build failed.'}
Get-FileHash -LiteralPath "$out\Pulse.exe" -Algorithm SHA256
if($Tests){
    & $csc @argsList '/target:exe' '/main:Pulse.Checks' "/out:$out\Pulse.Tests.exe" @source "$PSScriptRoot\Tests\Checks.cs"
    if($LASTEXITCODE) {throw 'Test build failed.'}
    if($PreviousAddon){ & "$out\Pulse.Tests.exe" (Resolve-Path -LiteralPath $PreviousAddon).Path }
    else { & "$out\Pulse.Tests.exe" }
    if($LASTEXITCODE) {throw 'Checks failed.'}
}
