using System;using System.IO;using System.Diagnostics;using System.Windows.Forms;
[assembly:System.Reflection.AssemblyVersion("2.5.1.0")]
[assembly:System.Reflection.AssemblyFileVersion("2.5.1")]
[assembly:System.Reflection.AssemblyInformationalVersion("2.5.1")]
class Portable {static void Main(string[] args){string dir=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Browser");try{Process.Start(new ProcessStartInfo(Path.Combine(dir,"electron.exe"),args.Length==1&&args[0]=="--check-game"?"--check-game":""){WorkingDirectory=dir,UseShellExecute=false});}catch(Exception){MessageBox.Show("Please extract the entire ZIP including the Browser folder.","Night City Driving");}}}



