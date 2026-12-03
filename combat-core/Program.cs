using ArenaCombat;
using System.Numerics;
using System.Collections.Generic;

static void Check(bool v,string name) { if(!v) throw new Exception(name); Console.WriteLine("PASS "+name); }
static void Tick(Combat c,int n,Input input=default) { for(int i=0;i<n;i++) c.Step(new Dictionary<int,Input>{{1,input}}); }
var c=new Combat(18);
var p=new Fighter(1,0,Vector2.Zero); var e=new Fighter(2,1,new Vector2(0,1.6f));
var ally=new Fighter(3,0,new Vector2(0,-1.7f)); var far=new Fighter(4,1,new Vector2(0,7));
c.Fighters.AddRange(new[]{p,e,ally,far});
Tick(c,1,new Input(Vector2.Zero,Vector2.UnitY,Command.Attack));
Tick(c,22);
Check(e.HP==91,"one attack impact");
Check(ally.HP==100&&far.HP==100,"team and range filtering");
Tick(c,1,new Input(Vector2.Zero,Vector2.UnitY,Command.Attack));
Check(p.State==Move.Attack2,"combo second strike");
Tick(c,22);
Tick(c,1,new Input(Vector2.Zero,Vector2.UnitY,Command.Attack));
Check(p.State==Move.Attack3,"combo finisher");
Tick(c,32);
Check(e.HP==67,"combo total damage");
Tick(c,1,new Input(Vector2.Zero,Vector2.UnitY,Command.Dash));
Tick(c,16);
Check(p.Position.Y>2,"dash moves actor");
Check(p.Cooldown[(int)Command.Dash]>0,"dash cooldown");
Tick(c,600,new Input(Vector2.UnitX,Vector2.Zero));
Check(p.Position.Length()<=18-p.Radius+.0001f,"circular arena boundary");
var d=new Combat();
var a=new Fighter(1,0,Vector2.Zero);var b=new Fighter(2,1,new Vector2(0,1.5f));
d.Fighters.AddRange(new[]{a,b});
Tick(d,1,new Input(Vector2.Zero,Vector2.Zero,Command.Ultimate,2));Tick(d,70);
Check(b.HP==64,"ultimate targeting and damage");
Check(a.Cooldown[(int)Command.Ultimate]>0,"ultimate cooldown");
Tick(d,1,new Input(Vector2.Zero,Vector2.Zero,Command.Ultimate));Tick(d,70);
Check(b.HP==64,"cooldown prevents repeat ultimate");
Console.WriteLine("All combat tests passed.");
