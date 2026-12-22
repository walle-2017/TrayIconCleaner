using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32;

internal static class Program
{
    const string Name = "TrayIconCleaner";
    const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    delegate bool EnumProc(IntPtr hwnd, IntPtr param);
    [StructLayout(LayoutKind.Sequential)] struct RECT { public int Left, Top, Right, Bottom; }
    [DllImport("user32.dll", CharSet=CharSet.Unicode)] static extern IntPtr FindWindow(string cls, string title);
    [DllImport("user32.dll")] static extern bool EnumChildWindows(IntPtr hwnd, EnumProc callback, IntPtr param);
    [DllImport("user32.dll", CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr hwnd, System.Text.StringBuilder name, int max);
    [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr hwnd, out RECT rect);
    [DllImport("user32.dll")] static extern bool PostMessage(IntPtr hwnd, uint msg, IntPtr wp, IntPtr lp);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hwnd, out uint pid);
    static string ClassOf(IntPtr hwnd) { var s = new System.Text.StringBuilder(256); GetClassName(hwnd,s,s.Capacity); return s.ToString(); }
    static bool IsExplorer(IntPtr hwnd) { uint pid; GetWindowThreadProcessId(hwnd,out pid); try { using(var p=Process.GetProcessById((int)pid)) return string.Equals(p.ProcessName,"explorer",StringComparison.OrdinalIgnoreCase); } catch { return false; } }
    static void Sweep(IntPtr hwnd) {
        RECT r; if (!GetClientRect(hwnd,out r)) return;
        int w=r.Right-r.Left,h=r.Bottom-r.Top;
        if(w<=0 || h<=0 || w>8192 || h>8192) return;
        for(int y=0;y<h;y+=8) for(int x=0;x<w;x+=8)
            PostMessage(hwnd,0x0200,IntPtr.Zero,new IntPtr((y<<16)|x));
    }
    static void Scan(IntPtr root) {
        if(root==IntPtr.Zero || !IsExplorer(root)) return;
        EnumChildWindows(root,delegate(IntPtr hwnd,IntPtr unused) {
            if(ClassOf(hwnd)=="ToolbarWindow32" && IsExplorer(hwnd)) Sweep(hwnd);
            return true;
        },IntPtr.Zero);
    }
    static void Refresh() {
        IntPtr tray=FindWindow("Shell_TrayWnd",null);
        if(tray!=IntPtr.Zero && IsExplorer(tray)) EnumChildWindows(tray,delegate(IntPtr hwnd,IntPtr unused) {
            if(ClassOf(hwnd)=="TrayNotifyWnd") Scan(hwnd); return true;
        },IntPtr.Zero);
        Scan(FindWindow("NotifyIconOverflowWindow",null));
    }
    static int Main(string[] args) {
        try {
            string arg=args.Length==0?"":args[0].ToLowerInvariant();
            if(arg=="--install" || arg=="--uninstall") {
                using(var key=Registry.CurrentUser.CreateSubKey(RunKey)) {
                    if(arg=="--install") key.SetValue(Name,"\""+System.Reflection.Assembly.GetExecutingAssembly().Location+"\"");
                    else key.DeleteValue(Name,false);
                }
                if(arg=="--install") Process.Start(System.Reflection.Assembly.GetExecutingAssembly().Location);
                else Stop();
                return 0;
            }
            if(arg=="--stop") { Stop(); return 0; }
            if(arg=="--once") { Refresh(); return 0; }
            if(arg!="") return 2;
            bool created;
            using(var mutex=new Mutex(true,@"Local\TrayIconCleaner.Singleton",out created)) {
                if(!created) return 0;
                using(var stop=new EventWaitHandle(false,EventResetMode.ManualReset,@"Local\TrayIconCleaner.Stop")) {
                    stop.Reset();
                    do { Refresh(); } while(!stop.WaitOne(60000));
                }
                mutex.ReleaseMutex();
            }
            return 0;
        } catch { return 1; }
    }
    static void Stop() { try { using(var e=EventWaitHandle.OpenExisting(@"Local\TrayIconCleaner.Stop")) e.Set(); } catch(WaitHandleCannotBeOpenedException) {} }
}
