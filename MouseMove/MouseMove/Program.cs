using System.Runtime.InteropServices;

class Program
{
    [DllImport("user32.dll")]
    static extern void mouse_event(uint dwFlags, int xd, int dy, uint dwData, UIntPtr dwExtraInfo);

    const uint Mouse_Event_move = 0x0001;

    static void Main() { 
        int count = 0;
        int right = 0;
        while(true){
            if(right == 0 )
            {
                mouse_event(Mouse_Event_move, 1, 0, 0, UIntPtr.Zero);            
                right = 1;
            }
            else
            {
                mouse_event(Mouse_Event_move, -1, 0, 0, UIntPtr.Zero);            
                right = 0;
            }
            count++;
            Thread.Sleep(42000);
        }    
    }
}



