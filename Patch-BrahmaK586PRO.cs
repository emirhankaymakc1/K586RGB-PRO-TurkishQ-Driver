using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

/*
 * Redragon Brahma K586RGB-PRO (Turkce Q / VID_320F&PID_5000) Yazilim Yamasi
 * Duzenleyen: Emirhan KAYMAKCIOGLU
 * GitHub    : https://github.com/emirhankaymakc1
 */

namespace BrahmaPatcher
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Console.Title = "Redragon K586RGB-PRO (TR-Q) Yama - Emirhan KAYMAKCIOGLU";
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("============================================================");
            Console.WriteLine(" Redragon Brahma K586RGB-PRO (TR-Q) VID/PID Yamasi");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(" Duzenleyen: Emirhan KAYMAKCIOGLU");
            Console.WriteLine(" GitHub    : https://github.com/emirhankaymakc1");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("============================================================\n");
            Console.ResetColor();

            if (!IsAdministrator())
            {
                Console.WriteLine("[*] Yonetici izni isteniyor...");
                try
                {
                    var psi = new ProcessStartInfo
                    {
                        FileName = Process.GetCurrentProcess().MainModule.FileName,
                        Arguments = string.Join(" ", args),
                        UseShellExecute = true,
                        Verb = "runas"
                    };
                    Process.Start(psi);
                }
                catch
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("[!] Yonetici izni verilmedi.");
                    Console.ResetColor();
                    Console.ReadKey();
                }
                return;
            }

            string targetDir = FindInstallDir(args.Length > 0 ? args[0] : null);
            if (string.IsNullOrEmpty(targetDir))
            {
                using (var dlg = new FolderBrowserDialog())
                {
                    dlg.Description = "Redragon K586RGB-PRO kurulu klasorunu secin";
                    if (dlg.ShowDialog() == DialogResult.OK)
                        targetDir = dlg.SelectedPath;
                    else
                        return;
                }
            }

            string exePath = FindMainExe(targetDir);
            if (string.IsNullOrEmpty(exePath))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[!] Klasorde Redragon K586RGB-PRO .exe dosyasi bulunamadi: " + targetDir);
                Console.ResetColor();
                Console.WriteLine("Cikmak icin bir tusa basin...");
                Console.ReadKey();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("[+] Hedef dosya: " + exePath);
            Console.ResetColor();

            foreach (var p in Process.GetProcesses())
            {
                try
                {
                    if (p.ProcessName.StartsWith("Redragon", StringComparison.OrdinalIgnoreCase))
                        p.Kill();
                }
                catch { }
            }
            Thread.Sleep(500);

            string bakPath = exePath + ".bak";
            if (!File.Exists(bakPath))
            {
                File.Copy(exePath, bakPath, true);
                Console.WriteLine("[+] Yedek olusturuldu: " + bakPath);
            }

            byte[] data = File.ReadAllBytes(bakPath);
            int count = 0;
            for (int i = 0; i <= data.Length - 4; i++)
            {
                if (data[i] == 0x45 && data[i + 1] == 0x0C && data[i + 2] == 0x04 && data[i + 3] == 0x50)
                {
                    data[i] = 0x0F;
                    data[i + 1] = 0x32;
                    data[i + 2] = 0x00;
                    data[i + 3] = 0x50;
                    count++;
                }
            }

            if (count > 0)
            {
                File.WriteAllBytes(exePath, data);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("[+] " + count + " adet VID/PID kaydi yamalandi (320F:5000).");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("[!] 45 0C 04 50 deseni bulunamadi.");
            }
            Console.ResetColor();

            PatchSkin(targetDir);

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n[OK] Tum islemler tamamlandi!");
            Console.ResetColor();
            Console.Write("Programi simdi baslatmak ister misiniz? (E/H): ");
            string ans = Console.ReadLine();
            if (!string.IsNullOrEmpty(ans) && (ans.StartsWith("e", StringComparison.OrdinalIgnoreCase) || ans.StartsWith("y", StringComparison.OrdinalIgnoreCase)))
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = exePath,
                    WorkingDirectory = targetDir,
                    UseShellExecute = true
                });
            }
        }

        static bool IsAdministrator()
        {
            var identity = WindowsIdentity.GetCurrent();
            var principal = new WindowsPrincipal(identity);
            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }

        static string FindInstallDir(string argDir)
        {
            string[] candidates = new[]
            {
                argDir,
                @"C:\Program Files (x86)\Redragon K586RGB-PRO Mechanical Keyboard",
                @"C:\Program Files (x86)\Redragon K586RGB-PRO Keyboard",
                @"C:\Program Files\Redragon K586RGB-PRO Mechanical Keyboard",
                @"C:\Program Files\Redragon K586RGB-PRO Keyboard"
            };
            foreach (var c in candidates)
            {
                if (!string.IsNullOrEmpty(c) && Directory.Exists(c))
                    return c;
            }
            return null;
        }

        static string FindMainExe(string dir)
        {
            foreach (var f in Directory.GetFiles(dir, "Redragon K586RGB-PRO*.exe"))
            {
                string name = Path.GetFileName(f);
                if (!name.EndsWith(".bak", StringComparison.OrdinalIgnoreCase) &&
                    !name.StartsWith("unins", StringComparison.OrdinalIgnoreCase))
                    return f;
            }
            return null;
        }

        static void PatchSkin(string targetDir)
        {
            string skinsDir = Path.Combine(targetDir, "Skins");
            string bgPath = Path.Combine(skinsDir, "main_normal.jpg");
            string iniPath = Path.Combine(skinsDir, "Main.ini");

            if (File.Exists(bgPath))
            {
                string bgBak = bgPath + ".bak";
                if (!File.Exists(bgBak)) File.Copy(bgPath, bgBak, true);

                using (var src = Image.FromFile(bgBak))
                using (var bmp = new Bitmap(src.Width, src.Height))
                using (var g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                    g.DrawImage(src, 0, 0, src.Width, src.Height);
                    using (var font = new Font("Segoe UI", 9.5f, FontStyle.Bold))
                    using (var brush = new SolidBrush(Color.FromArgb(220, 220, 220)))
                    {
                        g.DrawString("D\u00fczenleyen: Emirhan KAYMAK\u00c7IO\u011eLU", font, brush, 465, 592);
                    }
                    bmp.Save(bgPath, ImageFormat.Jpeg);
                }
                Console.WriteLine("[+] Arayuz gorseline imza eklendi.");
            }

            if (File.Exists(iniPath))
            {
                string iniBak = iniPath + ".bak";
                if (!File.Exists(iniBak)) File.Copy(iniPath, iniBak, true);
                string text = File.ReadAllText(iniBak, Encoding.Unicode);
                text = Regex.Replace(text, @"(?m)^Link\s*=.*$", "Link = https://github.com/emirhankaymakc1");
                if (!Regex.IsMatch(text, @"(?m)^DEARMO_LINK\s*="))
                {
                    text = Regex.Replace(text, @"(?m)^(\[BUTTONINFO\])", "$1\r\nDEARMO_LINK = 465,588,275,24,\"GitHub\"");
                }
                File.WriteAllText(iniPath, text, Encoding.Unicode);
                Console.WriteLine("[+] Tiklanabilir GitHub baglantisi eklendi.");
            }
        }
    }
}
