using System;using System.IO;using System.Diagnostics;using System.Reflection;using System.Windows.Forms;
[assembly:AssemblyVersion("2.5.0.0")]
class Game{static void Main(){try{string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"NightCityDriving");Directory.CreateDirectory(dir);string page=Path.Combine(dir,"index.html");using(var input=Assembly.GetExecutingAssembly().GetManifestResourceStream("game"))using(var output=File.Create(page))input.CopyTo(output);
foreach(var root in new[]{Environment.SpecialFolder.ProgramFilesX86,Environment.SpecialFolder.ProgramFiles,Environment.SpecialFolder.LocalApplicationData}){string edge=Path.Combine(Environment.GetFolderPath(root),@"Microsoft\Edge\Application\msedge.exe");if(File.Exists(edge)){Process.Start(edge,"--app=\""+new Uri(page).AbsoluteUri+"\" --start-maximized");return;}}Process.Start(page);}catch(Exception e){MessageBox.Show(e.Message,"Night City Driving");}}}


