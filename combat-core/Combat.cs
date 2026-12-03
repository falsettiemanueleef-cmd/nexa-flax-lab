using System;
using System.Collections.Generic;
using System.Numerics;

namespace ArenaCombat;

// Original engine-independent prototype. Units: metres, seconds, HP.
// Fixed 60 Hz simulation; rendering must interpolate independently.
public enum Move { Idle, Walk, Attack1, Attack2, Attack3, Dash, Skill1, Skill2, Ultimate, Hit, Dead }
public enum Command { Attack, Dash, Skill1, Skill2, Ultimate }
public sealed class Fighter {
    public readonly int Id, Team;
    public Vector2 Position, Facing = Vector2.UnitY;
    public float HP = 100, Radius = .42f, Speed = 5.2f;
    public Move State = Move.Idle;
    public int Combo, LockedTarget = -1;
    public float Remaining, Recovery, HitAt, Damage, Reach, Cone;
    public bool HitDone;
    public Vector2 DashDirection;
    public readonly float[] Cooldown = new float[5];
    public Command? Buffered;
    public float BufferTime;
    public Fighter(int id,int team,Vector2 position) { Id=id; Team=team; Position=position; }
}
public readonly record struct Input(Vector2 Stick, Vector2 Aim, Command? Press = null, int LockTarget = -1);
public readonly record struct Impact(int Source,int Target,float Damage,Move Move);
public sealed class Combat {
    public const float Dt = 1f/60f;
    public readonly float ArenaRadius;
    public readonly List<Fighter> Fighters = new();
    public readonly List<Impact> Impacts = new();
    public Combat(float radius=18) { if(radius<=1) throw new ArgumentOutOfRangeException(); ArenaRadius=radius; }
    public static Vector2 Unit(Vector2 v) => v.LengthSquared()>1e-8f?Vector2.Normalize(v):Vector2.Zero;
    private static Vector2 Limit(Vector2 v,float max) => v.LengthSquared()>max*max?Unit(v)*max:v;
    private bool Alive(Fighter f)=>f.HP>0;
    private Fighter? Find(Fighter f,int id) => Fighters.Find(x=>x.Id==id&&x.Team!=f.Team&&Alive(x));
    private Fighter? Target(Fighter f,float range,Vector2 aim) {
        var locked=Find(f,f.LockedTarget);
        if(locked!=null && Vector2.Distance(f.Position,locked.Position)<=range) return locked;
        Fighter? best=null; float score=float.PositiveInfinity;
        foreach(var x in Fighters) {
            if(x.Team==f.Team||!Alive(x)) continue;
            var delta=x.Position-f.Position; float d=delta.Length();
            if(d>range) continue;
            float s=d+(aim!=Vector2.Zero?(1-Vector2.Dot(Unit(delta),aim))*range:0);
            if(s<score || (s==score&&(best==null||x.Id<best.Id))) {best=x;score=s;}
        }
        return best;
    }
    private void Start(Fighter f,Command c,Vector2 aim,Vector2 stick) {
        if(f.Cooldown[(int)c]>0) return;
        var direction=Unit(aim);
        if(c==Command.Dash) {
            f.State=Move.Dash; f.Remaining=.22f; f.Cooldown[(int)c]=3;
            f.DashDirection=direction!=Vector2.Zero?direction:stick!=Vector2.Zero?Unit(stick):f.Facing;
            f.Facing=f.DashDirection; f.HitDone=true; return;
        }
        var enemy=Target(f,c==Command.Attack?3.2f:8f,direction);
        if(direction==Vector2.Zero) direction=enemy!=null?Unit(enemy.Position-f.Position):f.Facing;
        if(direction!=Vector2.Zero)f.Facing=direction;
        if(c==Command.Attack) {
            f.Combo=f.Recovery>0?(f.Combo%3)+1:1;
            f.State=(Move)((int)Move.Attack1+f.Combo-1);
            f.Remaining=f.Combo==3?.48f:.32f; f.HitAt=f.Remaining-(f.Combo==3?.23f:.13f);
            f.Damage=f.Combo==3?15:9; f.Reach=2.2f; f.Cone=.15f; f.Recovery=.9f;
        } else {
            f.Combo=0;
            (f.State,f.Remaining,f.HitAt,f.Damage,f.Reach,f.Cone,f.Cooldown[(int)c])=c switch {
                Command.Skill1=>(Move.Skill1,.55f,.29f,20f,4.2f,.45f,5f),
                Command.Skill2=>(Move.Skill2,.65f,.30f,24f,3.8f,-.2f,8f),
                _=>(Move.Ultimate,1.05f,.52f,36f,5.4f,-1f,18f)
            };
        }
        f.HitDone=false;
    }
    public void Step(IReadOnlyDictionary<int,Input> inputs) {
        Impacts.Clear();
        foreach(var f in Fighters) {
            if(!Alive(f)) { f.State=Move.Dead; continue; }
            var i=inputs.TryGetValue(f.Id,out var v)?v:default;
            for(int j=0;j<f.Cooldown.Length;j++) f.Cooldown[j]=Math.Max(0,f.Cooldown[j]-Dt);
            f.Recovery=Math.Max(0,f.Recovery-Dt);
            f.BufferTime=Math.Max(0,f.BufferTime-Dt);
            if(f.BufferTime<=0) f.Buffered=null;
            if(i.LockTarget>=0) f.LockedTarget=i.LockTarget;
            if(i.Press.HasValue) { f.Buffered=i.Press; f.BufferTime=.18f; }
            if(f.Remaining>0) {
                f.Remaining=Math.Max(0,f.Remaining-Dt);
                if(f.State==Move.Dash) f.Position+=f.DashDirection*17f*Dt;
                else if(!f.HitDone&&f.Remaining<=f.HitAt) {
                    f.HitDone=true;
                    foreach(var enemy in Fighters) {
                        if(enemy.Team==f.Team||!Alive(enemy))continue;
                        var delta=enemy.Position-f.Position;
                        if(delta.Length()>f.Reach+enemy.Radius||Vector2.Dot(Unit(delta),f.Facing)<f.Cone) continue;
                        if(enemy.State==Move.Dash)continue;
                        Impacts.Add(new Impact(f.Id,enemy.Id,f.Damage,f.State));
                    }
                }
            }
            if(f.Remaining<=0) {
                if(f.Buffered is Command cmd && f.Cooldown[(int)cmd]<=0) {
                    f.Buffered=null; Start(f,cmd,i.Aim,i.Stick);
                } else {
                    var stick=Limit(i.Stick,1);
                    f.State=stick.LengthSquared()>.0064f?Move.Walk:Move.Idle;
                    if(f.State==Move.Walk) {f.Facing=Unit(stick); f.Position+=stick*f.Speed*Dt;}
                }
            }
            f.Position=Limit(f.Position,ArenaRadius-f.Radius);
        }
        foreach(var hit in Impacts) {
            var enemy=Fighters.Find(x=>x.Id==hit.Target);
            if(enemy==null||!Alive(enemy)) continue;
            enemy.HP=Math.Max(0,enemy.HP-hit.Damage);
            if(!Alive(enemy)) {enemy.State=Move.Dead; enemy.Remaining=0;}
            else if(enemy.State is Move.Idle or Move.Walk or Move.Hit) {
                enemy.State=Move.Hit; enemy.Remaining=.12f;enemy.HitDone=true;
            }
        }
        // Resolve body separation twice; enforce circular playable boundary.
        for(int pass=0;pass<2;pass++) {
            for(int a=0;a<Fighters.Count;a++)for(int b=a+1;b<Fighters.Count;b++) {
                var x=Fighters[a];var y=Fighters[b];if(!Alive(x)||!Alive(y))continue;
                var d=y.Position-x.Position;float dist=d.Length(),overlap=x.Radius+y.Radius-dist;
                if(overlap<=0)continue;
                var n=dist>1e-5f?d/dist:Vector2.UnitX;
                x.Position-=n*overlap*.5f;y.Position+=n*overlap*.5f;
            }
            foreach(var f in Fighters)f.Position=Limit(f.Position,ArenaRadius-f.Radius);
        }
    }
}
