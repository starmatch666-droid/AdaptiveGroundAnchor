namespace AdaptiveGroundAnchor {
 public enum Mode { Auto, Permanent, Off }
 public sealed class Policy {
  public Mode mode;
  public bool held;
  public float still, cooldown, grace;
  // Use a body-fixed position window, not a count of perfect physics frames.
  double lat0,lon0,speedSum,verticalSum,spinSum;
  public double drift;
  public string reason="";
  public bool Moving(float dt,double lat,double lon,double radius,double speed,double vertical,double spin){
   if(still<=0){
    lat0=lat;lon0=lon;speedSum=verticalSum=spinSum=0;
   }
   const double rad=System.Math.PI/180;
   double x=System.Math.IEEERemainder(lon-lon0,360)*System.Math.Cos(lat0*rad);
   double y=lat-lat0;
   drift=radius*rad*System.Math.Sqrt(x*x+y*y);
   double t=still+dt;
   speedSum+=speed*dt;verticalSum+=vertical*dt;spinSum+=spin*dt;
   if(!(radius>0 && drift<.09))reason="位移";
   else if(!(speed<.35) || (t>=.5 && speedSum>.085*t))reason="地速";
   else if(!(vertical<.25) || (t>=.5 && verticalSum>.06*t))reason="垂速";
   else if(!(spin<8) || (t>=.5 && spinSum>1.25*t))reason="角速度";
   else return false;
   return true;
  }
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
