using System;
using System.Collections.Generic;
using UnityEngine;
[assembly: System.Reflection.AssemblyVersion("0.1.1.0")]
[assembly: KSPAssembly("AdaptiveGroundAnchor",0,1)]
namespace AdaptiveGroundAnchor {
 [DefaultExecutionOrder(900)]
 public sealed class AdaptiveGroundAnchorModule : VesselModule {
  readonly Policy p=new Policy();
  readonly List<ModuleEngines> engines=new List<ModuleEngines>();
  readonly List<PartModule> dampeners=new List<PartModule>();
  bool dirty=true, subscribed, ownContact; static bool announced;
  int partCount=-1;
  float refresh;
  bool manual,clamped;
  static readonly KeyBinding[] keys={
   GameSettings.PITCH_DOWN,GameSettings.PITCH_UP,GameSettings.YAW_LEFT,GameSettings.YAW_RIGHT,
   GameSettings.ROLL_LEFT,GameSettings.ROLL_RIGHT,GameSettings.THROTTLE_UP,GameSettings.THROTTLE_FULL,
   GameSettings.TRANSLATE_DOWN,GameSettings.TRANSLATE_UP,GameSettings.TRANSLATE_LEFT,
   GameSettings.TRANSLATE_RIGHT,GameSettings.TRANSLATE_FWD,GameSettings.TRANSLATE_BACK,
   GameSettings.WHEEL_STEER_LEFT,GameSettings.WHEEL_STEER_RIGHT,GameSettings.WHEEL_THROTTLE_UP,
   GameSettings.WHEEL_THROTTLE_DOWN,GameSettings.LAUNCH_STAGES };
  static readonly AxisBinding[] axes={GameSettings.AXIS_PITCH,GameSettings.AXIS_ROLL,GameSettings.AXIS_YAW,
   GameSettings.AXIS_TRANSLATE_X,GameSettings.AXIS_TRANSLATE_Y,GameSettings.AXIS_TRANSLATE_Z,
   GameSettings.AXIS_WHEEL_STEER,GameSettings.AXIS_WHEEL_THROTTLE};
  public override Activation GetActivation(){return Activation.FlightScene|Activation.LoadedVessels;}
  protected override void OnSave(ConfigNode node){
   node.SetValue("agaMode",p.mode.ToString(),true);
   node.SetValue("agaHeld",p.held.ToString(),true);
  }
  protected override void OnLoad(ConfigNode node){
   Mode mode; bool held;
   if(Enum.TryParse(node.GetValue("agaMode"),out mode) && Enum.IsDefined(typeof(Mode),mode)) p.mode=mode;
   p.held=p.mode!=Mode.Off && bool.TryParse(node.GetValue("agaHeld"),out held) && held;
   p.Resume();
  }
  protected override void OnStart(){
   if(!HighLogic.LoadedSceneIsFlight || subscribed)return;
   subscribed=true;
   GameEvents.onVesselGoOffRails.Add(Resume);
   GameEvents.onVesselWasModified.Add(Modified);
   GameEvents.onStageActivate.Add(Stage);
   GameEvents.onPartActionUICreate.Add(Menu);
   GameEvents.onPartActionUIDismiss.Add(Remove);
   if(!announced){Debug.Log("[AGA] AdaptiveGroundAnchor 0.1.1 ready");announced=true;}
  }
  void OnDestroy(){
   if(!subscribed)return;
   GameEvents.onVesselGoOffRails.Remove(Resume);
   GameEvents.onVesselWasModified.Remove(Modified);
   GameEvents.onStageActivate.Remove(Stage);
   GameEvents.onPartActionUICreate.Remove(Menu);
   GameEvents.onPartActionUIDismiss.Remove(Remove);
   foreach(var item in menus) Clean(item.Key,item.Value);
   menus.Clear();
   Release();
  }
  bool Supported(){
   if(vessel==null || vessel.isEVA || vessel.rootPart==null)return false;
   switch(vessel.vesselType){
    case VesselType.Debris: case VesselType.Flag: case VesselType.SpaceObject:
    case VesselType.Unknown: case VesselType.DroppedPart: return false;
   }
   return true;
  }
  bool Ground(){
   return Supported() && vessel.Landed && !vessel.Splashed && (vessel.situation==Vessel.Situations.LANDED || vessel.situation==Vessel.Situations.PRELAUNCH);
  }
  public override void OnGoOffRails(){
   // VesselModule callbacks precede the global off-rails event, also during scene load.
   dirty=true;p.Resume();
   if(p.held && Ground() && !ManualAfterRefresh()){
    if(p.mode==Mode.Auto && Intent())Drive();
    else Hold();
   }
  }
  public override void OnUnloadVessel(){dirty=true;Release();}
  bool ManualAfterRefresh(){Cache();manual=Manual();return manual || clamped;}
  void Modified(Vessel v){if(v==vessel)dirty=true;}
  void Stage(int index){if(vessel!=null && vessel.isActiveVessel)Drive();}
  void Resume(Vessel v){
   if(v!=vessel)return;
   dirty=true;p.Resume();
   if(p.held && Ground()) Tick(0);
   if(Ground())Trace("resume held="+p.held);
  }
  void Cache(){
   engines.Clear();dampeners.Clear();clamped=false;
   partCount=vessel.parts.Count;
   for(int i=0;i<partCount;i++){
    Part part=vessel.parts[i];if(part==null)continue;
    for(int j=0;j<part.Modules.Count;j++){
     PartModule mod=part.Modules[j]; if(mod==null)continue;
     if(mod is LaunchClamp || mod.moduleName=="ELExtendingLaunchClamp")clamped=true;
     if(mod is ModuleEngines)engines.Add((ModuleEngines)mod);
     if(mod.moduleName=="USI_InertialDampener")dampeners.Add(mod);
    }
   }
   dirty=false;
  }
  bool Manual(){
   foreach(PartModule mod in dampeners)
    if(mod!=null && mod.Fields!=null && mod.Fields["isActive"]!=null && true.Equals(mod.Fields.GetValue("isActive")))return true;
   return false;
  }
  static bool InputNow(){
   foreach(KeyBinding k in keys)if(k!=null && k.GetKey())return true;
   foreach(AxisBinding a in axes)if(a!=null && Mathf.Abs(a.GetAxis())>.12f)return true;
   return false;
  }
  bool Intent(){
   FlightCtrlState s=vessel.ctrlState;
   if(s!=null && (Mathf.Abs(s.wheelThrottle)>.035f || Mathf.Abs(s.wheelSteer)>.035f ||
     Mathf.Abs(s.X)+Mathf.Abs(s.Y)+Mathf.Abs(s.Z)>.04f))return true;
   foreach(ModuleEngines e in engines)
    if(e!=null && (e.finalThrust>.001f || (e.EngineIgnited && s!=null && s.mainThrottle>.001f)))return true;
   return vessel.isActiveVessel && InputNow();
  }
  void Drive(){
   if(p.mode!=Mode.Auto)return;
   if(p.held)Trace("released command");lastBlock="驾驶输入";p.Drive();Release();
  }
  void Release(){
   if(!ownContact)return;
   ownContact=false;
   if(vessel==null || vessel.parts==null || manual)return;
   foreach(Part part in vessel.parts)if(part!=null && part.PermanentGroundContact)return;
   vessel.permanentGroundContact=false;
  }
  void Hold(){
   if(!vessel.permanentGroundContact){vessel.permanentGroundContact=true;ownContact=true;}
   for(int i=0;i<vessel.parts.Count;i++){
    Part part=vessel.parts[i];if(part==null)continue;
    Rigidbody rb=part.Rigidbody;
    if(rb==null || rb.isKinematic || rb.IsSleeping())continue;
    rb.velocity=Vector3.zero;rb.angularVelocity=Vector3.zero;
   }
  }
  string lastBlock="";
  float lastTime=-10;
  void Trace(string msg){
   if(vessel!=null && vessel.isActiveVessel)
    Debug.Log("[AGA] "+vessel.vesselName+" "+msg+" t="+p.still.ToString("F2")+" v="+vessel.srfSpeed.ToString("F3")+" vz="+vessel.verticalSpeed.ToString("F3")+" spin="+(vessel.angularVelocity.magnitude*Mathf.Rad2Deg).ToString("F2")+" drift="+p.drift.ToString("F3"));
  }
  public override void OnGoOnRails(){
   if(Ground())Trace("warp held="+p.held+" last="+lastBlock);
  }
  void Tick(float dt){
   if(!Ground() || p.mode==Mode.Off){if(p.held)Trace("released ground="+vessel.situation);manual=false;clamped=false;dirty=true;p.Clear(0);Release();return;}
   if(dirty || partCount!=vessel.parts.Count)Cache();
   manual=Manual();
   if(manual || clamped){p.Clear(0);Release();return;}
   double speed=vessel.srfSpeed, vertical=Math.Abs(vessel.verticalSpeed);
   float spin=vessel.angularVelocity.magnitude*Mathf.Rad2Deg;
   bool stable=true;
   bool intent=(p.mode!=Mode.Permanent || !p.held) && Intent();
   bool was=p.held;
   if(!was && !intent && p.cooldown<=0 && dt>0)
    stable=!p.Moving(dt,vessel.latitude,vessel.longitude,vessel.mainBody.Radius,speed,vertical,spin);
   if(intent || !stable){
    lastBlock=intent?"控制/推力":p.reason;
    if(Time.unscaledTime-lastTime>=3 && speed<.5 && vessel.isActiveVessel){
     Trace("blocked="+lastBlock);lastTime=Time.unscaledTime;
    }
   }
   p.Step(dt,true,!stable,intent,speed>1 || vertical>1 || spin>10);
   if(p.held)Hold();else Release();
   if(!was && p.held){Trace("Held");lastBlock="";}
   if(was && !p.held)Trace(intent?"released input":"released impact");
  }
  void FixedUpdate(){
   if(!subscribed || vessel==null || !vessel.loaded || vessel.packed || FlightDriver.Pause)return;
   Tick(Time.fixedDeltaTime);
  }
  void Update(){
   if(!subscribed || vessel==null || !vessel.loaded || FlightDriver.Pause)return;
   if(vessel.isActiveVessel && !vessel.packed && p.mode==Mode.Auto && (p.held || p.still>0) && InputNow())Drive();
   if(menus.Count>0 && Time.unscaledTime>=refresh){refresh=Time.unscaledTime+.2f;Labels();}
  }
  readonly Dictionary<Part,BaseEvent[]> menus=new Dictionary<Part,BaseEvent[]>();
  static BaseEvent Button(Part part,string name,BaseEventDelegate action){
   BaseEvent b=new BaseEvent(part.Events,name,action,new KSPEvent{guiActive=true,guiActiveUnfocused=false,guiName=name,active=true});
   part.Events.Add(b);return b;
  }
  void Menu(Part part){
   if(part==null || part.vessel!=vessel || !Supported() || menus.ContainsKey(part))return;
   menus[part]=new[]{Button(part,"AGA_mode",Cycle),Button(part,"AGA_release",Unlock)};
   Labels();
  }
  static void Clean(Part part,BaseEvent[] group){
   if(part==null || part.Events==null)return;
   foreach(var b in group)part.Events.Remove(b);
  }
  void Remove(Part part){
   BaseEvent[] group;
   if(part!=null && menus.TryGetValue(part,out group)){Clean(part,group);menus.Remove(part);}
  }
  void Cycle(){
   p.mode=p.mode==Mode.Auto?Mode.Permanent:p.mode==Mode.Permanent?Mode.Off:Mode.Auto;
   if(p.mode==Mode.Off){p.Clear(0);Release();}
   if(vessel!=null && vessel.isActiveVessel)ScreenMessages.PostScreenMessage("自适应地面固定 · "+(p.mode==Mode.Auto?"自动":p.mode==Mode.Permanent?"永久，请在驾驶前解除":"关闭"),2f,ScreenMessageStyle.UPPER_CENTER);
   Labels();
  }
  void Unlock(){
   if(manual || clamped || p.mode==Mode.Off)return;
   if(p.mode==Mode.Permanent)p.mode=Mode.Off;
   p.Clear(5);Release();Labels();
  }
  void Labels(){
   string mode=p.mode==Mode.Auto?"自动":p.mode==Mode.Permanent?"永久":"关闭";
   string state=clamped?"发射夹固定":manual?"MKS 手动固定":p.mode==Mode.Off?"已停用":p.held?"已固定":!Ground()?"待命":
    p.cooldown>0?"冷却 "+p.cooldown.ToString("0.0")+"s":"静止 "+p.still.ToString("0.0")+"/3s";
   foreach(var item in menus.Values){
    item[0].guiName="自适应地面固定 · "+mode+" >";
    bool ready=Ground() && !manual && !clamped && p.mode!=Mode.Off;
    string reason=ready && !p.held && lastBlock!=""?" · 上次中断 "+lastBlock:"";
    item[1].guiName=state+reason+(!ready?"":p.mode==Mode.Permanent?" · 解除并关闭":" · 解除 5s");
   }
  }
 }
}
