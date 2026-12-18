namespace AdaptiveGroundAnchor {
 public enum Mode { Auto, Permanent, Off }
 public sealed class Policy {
  public Mode mode;
  public bool held;
  public float still, cooldown, grace;
  public void Clear(float delay) {
   held=false; still=grace=0; cooldown=delay;
  }
  public void Resume() { if(held) grace=0.75f; else still=0; }
  public void Drive() { if(mode==Mode.Auto) Clear(5); }
  public void Step(float dt,bool valid,bool moving,bool intent,bool impact) {
   if(!valid || mode==Mode.Off) { Clear(0); return; }
   if(intent && (mode==Mode.Auto || !held)) { Clear(5); return; }
   if(held) {
    if(mode==Mode.Auto && grace<=0 && impact) Clear(5);
    else grace=System.Math.Max(0,grace-dt);
    return;
   }
   if(cooldown>0) {cooldown=System.Math.Max(0,cooldown-dt); still=0; return;}
   if(moving) {still=0; return;}
   still+=dt;
   if(still>=2.9999f) held=true;
  }
 }
}
