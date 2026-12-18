using System;
using AdaptiveGroundAnchor;
class Tests {
 static int count;
 static void Check(bool ok){count++; if(!ok)throw new Exception("Case "+count);}
 static void Main(){
  Policy p=new Policy();
  Action stop=()=>p.Step(1,true,false,false,false);
  stop();stop();Check(!p.held);
  p.Step(1,true,true,false,false);stop();Check(!p.held);
  stop();stop();Check(p.held);
  p.Resume();p.Step(.02f,true,true,false,true); Check(p.held);
  p.Drive();Check(!p.held);
  for(int i=0;i<5;i++)stop();Check(!p.held);
  stop();stop();stop();Check(p.held);
  p.Step(.02f,true,false,true,false);Check(!p.held);
  p.Clear(0);p.mode=Mode.Permanent;stop();stop();stop();p.Drive();Check(p.held);
  p.Step(.02f,false,false,false,false);Check(!p.held);
  p.mode=Mode.Off;stop();stop();stop();Check(!p.held);
  p.mode=Mode.Auto;stop();stop();stop();p.Step(.02f,true,true,false,true);Check(!p.held);
  p.Clear(0);for(int i=0;i<150;i++)p.Step(.02f,true,false,false,false);Check(p.held);
  p.Resume();p.Step(.02f,true,false,true,true);Check(!p.held);
  Action<double,double,double,double> sample=(distance,speed,vz,spin)=>{
   bool moving=p.Moving(.02f, distance*180/System.Math.PI/3375800,111,3375800,speed,vz,spin);
   p.Step(.02f,true,moving,false,false);
  };
  p.Clear(0);
  for(int i=0;i<150;i++)sample(i%2==0?.002:0,i%7==0?.18:.01,.02,i%5==0?3:.1);
  Check(p.held);
  p.Clear(0);
  for(int i=0;i<250;i++)sample(i*.0008,.04,0,0);
  Check(!p.held && p.reason=="位移");
  p.Clear(0);
  for(int i=0;i<200;i++)sample(0,0,0,2);
  Check(!p.held && p.reason=="角速度");
  p.Clear(0);
  for(int i=0;i<149;i++)sample(0,0,0,0);
  sample(0,.6,0,0);Check(!p.held && p.still==0);
  sample(0,.01,.26,0);Check(p.reason=="垂速" && p.still==0);
  sample(0,double.NaN,0,0);Check(p.still==0);
  Console.WriteLine("PASS "+count+" checks");
 }
}
