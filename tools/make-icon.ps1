# Generates src/StreamFit/Assets/streamfit.ico (rounded tile, landscape phone outline, expanding arrows).
Add-Type -AssemblyName System.Drawing
$out = Join-Path $PSScriptRoot '..\src\StreamFit\Assets\streamfit.ico'

function New-RoundPath([single]$x,[single]$y,[single]$w,[single]$h,[single]$r) {
    $p = New-Object System.Drawing.Drawing2D.GraphicsPath
    $d = $r * 2
    $p.AddArc($x, $y, $d, $d, 180, 90); $p.AddArc($x+$w-$d, $y, $d, $d, 270, 90)
    $p.AddArc($x+$w-$d, $y+$h-$d, $d, $d, 0, 90); $p.AddArc($x, $y+$h-$d, $d, $d, 90, 90)
    $p.CloseFigure(); return $p
}

function Render([int]$s) {
    $bmp = New-Object System.Drawing.Bitmap $s, $s, ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = 'AntiAlias'; $g.Clear([System.Drawing.Color]::Transparent)
    $k = $s / 256.0
    $tile = New-RoundPath (8*$k) (8*$k) (240*$k) (240*$k) (56*$k)
    $g.FillPath((New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255,0,103,192))), $tile)
    $pen = New-Object System.Drawing.Pen ([System.Drawing.Color]::White), (14*$k)
    $pen.LineJoin = 'Round'; $pen.StartCap = 'Round'; $pen.EndCap = 'Round'
    $phone = New-RoundPath (72*$k) (92*$k) (112*$k) (72*$k) (14*$k)
    $g.DrawPath($pen, $phone)
    $g.FillEllipse([System.Drawing.Brushes]::White, (176*$k), (122*$k), (8*$k), (12*$k))  # speaker dot
    # expanding arrows left and right
    $g.DrawLines($pen, @( (New-Object System.Drawing.PointF (54*$k),(112*$k)), (New-Object System.Drawing.PointF (34*$k),(128*$k)), (New-Object System.Drawing.PointF (54*$k),(144*$k)) ))
    $g.DrawLines($pen, @( (New-Object System.Drawing.PointF (202*$k),(112*$k)), (New-Object System.Drawing.PointF (222*$k),(128*$k)), (New-Object System.Drawing.PointF (202*$k),(144*$k)) ))
    $g.Dispose(); return $bmp
}

$sizes = 16,24,32,48,64,128,256
$pngs = foreach ($s in $sizes) {
    $b = Render $s; $ms = New-Object System.IO.MemoryStream
    $b.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png); $b.Dispose(); ,$ms.ToArray()
}
$fs = [System.IO.File]::Create($out); $bw = New-Object System.IO.BinaryWriter $fs
$bw.Write([uint16]0); $bw.Write([uint16]1); $bw.Write([uint16]$sizes.Count)
$offset = 6 + 16 * $sizes.Count
for ($i=0; $i -lt $sizes.Count; $i++) {
    $s = $sizes[$i]; $dim = if ($s -ge 256) { 0 } else { $s }
    $bw.Write([byte]$dim); $bw.Write([byte]$dim); $bw.Write([byte]0); $bw.Write([byte]0)
    $bw.Write([uint16]1); $bw.Write([uint16]32); $bw.Write([uint32]$pngs[$i].Length); $bw.Write([uint32]$offset)
    $offset += $pngs[$i].Length
}
foreach ($p in $pngs) { $bw.Write($p) }
$bw.Close(); $fs.Close()
Write-Host "wrote $out"
