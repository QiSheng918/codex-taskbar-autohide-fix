using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

internal static class CodexTaskbarFix {
    [ComImport,Guid("602D4995-B13A-429b-A66E-1935E44F4317"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface ITaskbarList2 {
        void HrInit();
        void AddTab(IntPtr h);
        void DeleteTab(IntPtr h);
        void ActivateTab(IntPtr h);
        void SetActiveAlt(IntPtr h);
        void MarkFullscreenWindow(IntPtr h,[MarshalAs(UnmanagedType.Bool)] bool fullscreen);
    }
    delegate void EventProc(IntPtr hook,uint ev,IntPtr h,int obj,int child,uint thread,uint time);
    [DllImport("user32.dll")] static extern IntPtr SetWinEventHook(uint first,uint last,IntPtr module,EventProc callback,uint pid,uint tid,uint flags);
    [DllImport("user32.dll")] static extern bool UnhookWinEvent(IntPtr hook);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h,out uint pid);
    [DllImport("user32.dll")] static extern bool IsZoomed(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode)] static extern int GetPackageFamilyName(IntPtr process,ref uint size,StringBuilder family);
    static readonly EventProc callback = OnWindow;
    static readonly Timer delay = new Timer();
    static IntPtr current, layoutHook;
    static int retries;

    static bool IsCodex(uint pid) {
        try {
            using (var p=Process.GetProcessById((int)pid)) {
                string name=p.ProcessName;
                if (!name.Equals("ChatGPT",StringComparison.OrdinalIgnoreCase) &&
                    !name.Equals("Codex",StringComparison.OrdinalIgnoreCase)) return false;
                uint n=256;
                var family=new StringBuilder((int)n);
                return GetPackageFamilyName(p.Handle,ref n,family)==0 &&
                    family.ToString()=="OpenAI.Codex_2p2nqsd0c76g0";
            }
        } catch (Exception) { return false; } // Window may already have closed.
    }
    static void Schedule() {
        delay.Stop();
        retries=1;
        delay.Interval=180;
        delay.Start();
    }
    static void Focus() {
        delay.Stop();
        if(layoutHook!=IntPtr.Zero) UnhookWinEvent(layoutHook);
        current=layoutHook=IntPtr.Zero;
        IntPtr h=GetForegroundWindow();
        uint pid;
        if(GetWindowThreadProcessId(h,out pid)==0 || !IsCodex(pid)) return;
        current=h;
        // Watch geometry changes only inside the foreground Codex process.
        layoutHook=SetWinEventHook(0x800B,0x800B,IntPtr.Zero,callback,pid,0,2);
        Schedule();
    }
    static void OnWindow(IntPtr hook,uint ev,IntPtr h,int obj,int child,uint thread,uint time) {
        if(ev==3 || ev==0x17) Focus(); // foreground or minimize end
        else if(h==current && obj==0 && child==0) Schedule();
    }
    static void Apply(object sender,EventArgs args) {
        delay.Stop();
        IntPtr h=current;
        uint pid;
        if(h==IntPtr.Zero || h!=GetForegroundWindow() || !IsZoomed(h) || IsIconic(h)
           || GetWindowThreadProcessId(h,out pid)==0 || !IsCodex(pid)) return;
        try {
            var shell=(ITaskbarList2)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("56FDF344-FD6D-11d0-958A-006097C9A090")));
            try { shell.HrInit(); shell.MarkFullscreenWindow(h,false); }
            finally { Marshal.ReleaseComObject(shell); }
        } catch (COMException) {} // Explorer can restart.
        if(retries-- > 0) { delay.Interval=750; delay.Start(); }
    }
    [STAThread] static void Main() {
        bool first;
        using(var guard=new System.Threading.Mutex(true,@"Local\CodexTaskbarFix_2p2nqsd0c76g0",out first)) {
            if(!first) return;
            delay.Tick+=Apply;
            var foreground=SetWinEventHook(3,3,IntPtr.Zero,callback,0,0,2);
            var restore=SetWinEventHook(0x17,0x17,IntPtr.Zero,callback,0,0,2);
            if(foreground==IntPtr.Zero) return;
            Focus();
            Application.Run();
            UnhookWinEvent(foreground);
            UnhookWinEvent(restore);
            UnhookWinEvent(layoutHook);
        }
    }
}
