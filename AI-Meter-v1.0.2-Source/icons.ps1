$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
Add-Type -AssemblyName System.Drawing
$img=[System.Drawing.Bitmap]::new("$PSScriptRoot\artwork.png")
$sizes=16,20,24,32,40,48,64,96,128,256
$writer=[IO.BinaryWriter]::new([IO.File]::Create("$PSScriptRoot\AI-Meter.ico"))
$writer.Write([uint16]0)
$writer.Write([uint16]1)
$writer.Write([uint16]$sizes.Count)
$offset=6+16*$sizes.Count
$frames=@()
foreach($size in $sizes){
 $bmp=[System.Drawing.Bitmap]::new($size,$size)
 $g=[System.Drawing.Graphics]::FromImage($bmp)
 $g.InterpolationMode='HighQualityBicubic'
 $g.PixelOffsetMode='HighQuality'
 $g.DrawImage($img,0,0,$size,$size)
 $g.Dispose()
 $memory=[IO.MemoryStream]::new()
 $bmp.Save($memory,[System.Drawing.Imaging.ImageFormat]::Png)
 $bytes=$memory.ToArray()
 if($size -in 16,32,48,128){[IO.File]::WriteAllBytes("$PSScriptRoot\extension\icon$size.png",$bytes)}
 $frames+=,$bytes
 $writer.Write([byte]($size%256))
 $writer.Write([byte]($size%256))
 $writer.Write([uint16]0)
 $writer.Write([uint16]1)
 $writer.Write([uint16]32)
 $writer.Write([int]$bytes.Length)
 $writer.Write([int]$offset)
 $offset+=$bytes.Length
 $bmp.Dispose()
 $memory.Dispose()
}
foreach($frame in $frames){$writer.Write([byte[]]$frame)}
$writer.Close()
$img.Dispose()
