using System.Runtime.InteropServices;
class Program {
 const string Elm="libelementary.so.1",Evas="libevas.so.1",Ecore="libecore.so.1";
 [DllImport(Elm)] static extern int elm_init(int argc,IntPtr argv);
 [DllImport(Elm)] static extern IntPtr elm_win_add(IntPtr parent,string name,int type);
 [DllImport(Elm)] static extern IntPtr elm_win_aux_hints_supported_get(IntPtr w);
 [DllImport(Elm)] static extern IntPtr elm_win_wl_window_get(IntPtr w);
 [DllImport(Elm)] static extern void elm_win_activate(IntPtr w);
 [DllImport(Elm)] static extern void elm_win_borderless_set(IntPtr w,bool value);
 [DllImport(Elm)] static extern IntPtr elm_config_engine_get();
 [DllImport(Elm)] static extern void elm_win_override_set(IntPtr w,bool value);
 [DllImport(Elm)] static extern void elm_win_layer_set(IntPtr w,int value);
 [DllImport(Elm)] static extern void elm_win_focus_skip_set(IntPtr w,bool value);
 [DllImport(Evas)] static extern IntPtr evas_object_evas_get(IntPtr obj);
 [DllImport(Evas)] static extern IntPtr evas_object_rectangle_add(IntPtr evas);
 [DllImport(Evas)] static extern IntPtr evas_object_text_add(IntPtr evas);
 [DllImport(Evas)] static extern void evas_object_text_font_set(IntPtr obj,string font,int size);
 [DllImport(Evas)] static extern void evas_object_text_text_set(IntPtr obj,string text);
 [DllImport(Evas)] static extern void evas_object_color_set(IntPtr obj,int r,int g,int b,int a);
 [DllImport(Evas)] static extern void evas_object_move(IntPtr obj,int x,int y);
 [DllImport(Evas)] static extern void evas_object_resize(IntPtr obj,int w,int h);
 [DllImport(Evas)] static extern void evas_object_show(IntPtr obj);
 [DllImport(Ecore)] static extern void ecore_main_loop_begin();
 [DllImport(Ecore)] static extern void ecore_main_loop_quit();
 [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int TimerCallback(IntPtr data);
 [DllImport(Ecore)] static extern IntPtr ecore_timer_add(double seconds,TimerCallback cb,IntPtr data);
 static TimerCallback timer=(p)=>{ecore_main_loop_quit();return 0;};
 static int Main(){var writer=new StreamWriter("/tmp/q60-overlay-managed.log"){AutoFlush=true};Console.SetOut(writer);Console.SetError(writer);try{
  Console.WriteLine("ENV="+Environment.GetEnvironmentVariable("ELM_ENGINE")+" RUNTIME="+Environment.GetEnvironmentVariable("XDG_RUNTIME_DIR"));Console.WriteLine("ELM_INIT="+elm_init(0,IntPtr.Zero));Console.WriteLine("ENGINE="+Marshal.PtrToStringAnsi(elm_config_engine_get()));
  var win=elm_win_add(IntPtr.Zero,"q60-sound-probe",11);Console.WriteLine("WINDOW="+win);if(win==IntPtr.Zero)return 2;
  Console.WriteLine("WL_WINDOW="+elm_win_wl_window_get(win));
  var hints=elm_win_aux_hints_supported_get(win);for(int i=0;hints!=IntPtr.Zero&&i<80;i++){Console.WriteLine("HINT="+Marshal.PtrToStringAnsi(Marshal.ReadIntPtr(hints)));hints=Marshal.ReadIntPtr(hints,IntPtr.Size);}
  elm_win_borderless_set(win,true);elm_win_override_set(win,false);elm_win_layer_set(win,250);
  evas_object_move(win,580,250);evas_object_resize(win,760,300);
  var canvas=evas_object_evas_get(win);var bg=evas_object_rectangle_add(canvas);evas_object_color_set(bg,18,30,44,255);evas_object_resize(bg,760,300);evas_object_show(bg);
  var text=evas_object_text_add(canvas);evas_object_text_font_set(text,"Sans",32);evas_object_text_text_set(text,"Звук · Проверка панели поверх видео");evas_object_color_set(text,255,255,255,255);evas_object_move(text,35,70);evas_object_show(text);evas_object_show(win);elm_win_activate(win);
  ecore_timer_add(10,timer,IntPtr.Zero);Console.WriteLine("OVERLAY_SHOWN");ecore_main_loop_begin();Console.WriteLine("OVERLAY_CLOSED");return 0;
 }catch(Exception e){Console.WriteLine(e);return 1;}}
}
