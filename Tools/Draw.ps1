Add-Type -AssemblyName System.Drawing
Add-Type -ReferencedAssemblies System.Drawing.Common,System.Drawing.Primitives,System.Private.Windows.Core,System.Private.Windows.GdiPlus -Path (Resolve-Path Tools/HudArt.cs)
[HudArt]::Generate((Resolve-Path Assets/_Game/UI).Path)

