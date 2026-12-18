using UnityEngine;
using KSP.UI.Screens;
namespace AdaptiveGroundAnchor {
 // One launcher per flight scene. No control or callback is attached to any Part.
 [KSPAddon(KSPAddon.Startup.Flight,false)]
 public sealed class AnchorPanel : MonoBehaviour {
  ApplicationLauncherButton button;
  Texture2D icon;
  bool visible,hidden;
  Rect rect=new Rect(80,140,314,164);
  void Start(){
   GameEvents.onHideUI.Add(Hide);
   GameEvents.onShowUI.Add(Show);
  }
  void Hide(){hidden=true;}
  void Show(){hidden=false;}
  void Update(){
   if(button!=null || !ApplicationLauncher.Ready || ApplicationLauncher.Instance==null)return;
   if(icon==null){
    icon=new Texture2D(38,38,TextureFormat.RGBA32,false);
    for(int i=0;i<38;i++)for(int y=0;y<38;y++){
     int x=Mathf.Abs(i-19),ring=x*x+(y-29)*(y-29);
     bool mark=(ring>=9 && ring<=30) || (x<=2 && y>=5 && y<=26)
       || (x<=9 && y>=19 && y<=21) || (x<=14 && Mathf.Abs(y-5-x*x/22)<=1)
       || (x>=9 && x<=15 && y>=12 && y<=17 && x+y>=26);
     icon.SetPixel(i,y,mark?new Color(.23f,.94f,.85f):Color.clear);
    }
    icon.Apply();
   }
   button=ApplicationLauncher.Instance.AddModApplication(()=>visible=true,()=>visible=false,null,null,null,null,
    ApplicationLauncher.AppScenes.FLIGHT|ApplicationLauncher.AppScenes.MAPVIEW,icon);
  }
  void OnDestroy(){
   GameEvents.onHideUI.Remove(Hide);
   GameEvents.onShowUI.Remove(Show);
   if(button!=null && ApplicationLauncher.Instance!=null)ApplicationLauncher.Instance.RemoveModApplication(button);
   if(icon!=null)Destroy(icon);
  }
  void OnGUI(){
   if(!visible || hidden || FlightDriver.Pause)return;
   var old=GUI.skin;
   try{
    GUI.skin=HighLogic.Skin;
    rect.x=Mathf.Clamp(rect.x,0,Mathf.Max(0,Screen.width-rect.width));
    rect.y=Mathf.Clamp(rect.y,0,Mathf.Max(0,Screen.height-rect.height));
    rect=GUILayout.Window(GetInstanceID(),rect,Draw,"自适应地面固定");
   }finally{GUI.skin=old;}
  }
  void Draw(int id){
   var v=FlightGlobals.ActiveVessel;
   var a=v==null?null:v.GetComponent<AdaptiveGroundAnchorModule>();
   if(GUI.Button(new Rect(rect.width-31,3,25,23),"X")){
    visible=false;if(button!=null)button.SetFalse(false);
   }
   GUILayout.Space(4);
   if(a==null)GUILayout.Label("等待载具加载");
   else{
    GUILayout.Label(v.vesselName,GUILayout.Width(284),GUILayout.Height(25));
    a.DrawControls();
   }
   GUI.DragWindow(new Rect(0,0,rect.width-34,26));
  }
 }
}
