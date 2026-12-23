Add-Type -AssemblyName System.Drawing
$b = New-Object Drawing.Bitmap 128,128
$g=[Drawing.Graphics]::FromImage($b)
$g.SmoothingMode='AntiAlias'
$brush=New-Object Drawing.Drawing2D.LinearGradientBrush ([Drawing.Point]::new(0,0)),([Drawing.Point]::new(96,120)),([Drawing.Color]::FromArgb(0,189,255)),([Drawing.Color]::FromArgb(18,68,214))
$g.FillEllipse($brush,1,1,126,126)
$p=[Drawing.Pen]::new([Drawing.Color]::White,13)
$p.StartCap=$p.EndCap=$p.LineJoin='Round'
$g.DrawLines($p,[Drawing.Point[]]@('32,37','83,37','32,91','76,91'))
$g.FillPolygon([Drawing.Brushes]::White,[Drawing.Point[]]@('95,59','100,73','114,78','100,83','95,98','90,83','76,78','90,73'))
$b.Save("$pwd\logo.png",[Drawing.Imaging.ImageFormat]::Png)
$stream=[IO.BinaryWriter]::new([IO.File]::Create("$pwd\Z.ico"))
$stream.Write([byte[]]@(0,0,1,0,1,0,128,128,0,0,1,0,32,0))
$data=[IO.File]::ReadAllBytes("$pwd\logo.png")
$stream.Write([int]$data.Length)
$stream.Write([int]22)
$stream.Write($data)
$stream.Close()
