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
  Console.WriteLine("PASS "+count+" checks");
 }
}
