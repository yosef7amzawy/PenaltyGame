using System;
using System.Collections.Generic;
using static FinalMinute.Renderer;
namespace FinalMinute;
internal sealed class Actors
{
    private readonly Renderer r;
    private readonly Random rand = new(9187);
    private readonly List<Particle> particles = new();
    private sealed class Particle { public float X,Y,VX,VY,Life,R,G,B; }
    public Actors(Renderer renderer)=>r=renderer;
    public void Celebrate(float x,float y)
    {
        for(int i=0;i<85;i++) { double a=rand.NextDouble()*Math.PI*2; float speed=75+(float)rand.NextDouble()*240; particles.Add(new(){X=x,Y=y,VX=(float)Math.Cos(a)*speed,VY=(float)Math.Sin(a)*speed+75,Life=1+(float)rand.NextDouble(),R=1,G=.45f+(float)rand.NextDouble()*.5f,B=(float)rand.NextDouble()*.45f}); }
    }
    public void Update(float dt) { for(int i=particles.Count-1;i>=0;i--){ var p=particles[i];p.X+=p.VX*dt;p.Y+=p.VY*dt;p.VY-=180*dt;p.Life-=dt;if(p.Life<=0) particles.RemoveAt(i); } }
    public void DrawKeeper(Simulation s)
    {
        r.Identity(); Color(0,0,0,.22f); Ellipse(s.KeeperX,321,65,12);
        // Mirroring is an explicit reflection matrix, with rotation and translation.
        float facing=(float)Math.Cos(s.Time*1.15)>=0?1:-1;
        r.Transform(s.KeeperX,s.KeeperY,facing,1,s.KeeperLean);
        Color(.055f,.09f,.12f); Ellipse(-20,-20,13,38); Ellipse(20,-20,13,38);
        Color(.12f,.17f,.19f); Ellipse(-22,-55,18,7); Ellipse(22,-55,18,7);
        Color(.82f,.29f,.11f); Ellipse(-39,65,14,34); Ellipse(39,65,14,34);
        Color(.94f,.43f,.15f); Rect(-35,0,70,88);
        Color(1,.58f,.24f); Rect(-26,13,7,63); Rect(19,13,7,63);
        Color(.12f,.14f,.14f); Rect(-35,-6,70,14);
        Color(.95f,.87f,.67f); Circle(0,110,24);
        Color(.12f,.105f,.085f); Ellipse(0,126,22,9);
        Color(.94f,.95f,.83f); Circle(-49,43,12); Circle(49,43,12);
        r.Identity();
    }
    public void DrawBall(Simulation s)
    {
        r.Identity(); Color(0,0,0,.27f); Ellipse(s.BallX,Math.Max(72,s.BallY-42*s.BallScale),58*s.BallScale,13*s.BallScale);
        r.Transform(s.BallX,s.BallY,s.BallScale,s.BallScale,s.BallRotation);
        Color(.16f,.19f,.18f); Circle(0,-3,52); Color(.92f,.94f,.88f); Circle(0,0,50);
        Color(.22f,.25f,.24f); Ring(0,0,50,50,2);
        Color(.10f,.15f,.15f); Circle(0,0,17,5); Circle(-36,19,11,5); Circle(36,19,11,5); Circle(0,-39,11,5);
        Color(.68f,.72f,.67f,.65f); Line(-14,9,-29,18,2);Line(14,9,29,18,2);Line(0,-17,0,-29,2);
        Color(1,1,1,.30f); Ellipse(-16,22,13,7); r.Identity();
    }
    public void DrawParticles()
    {
        r.Identity(); foreach(var p in particles){ Color(p.R,p.G,p.B,Math.Clamp(p.Life,0,1)); Circle(p.X,p.Y,3,8); }
    }
}
