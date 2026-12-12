using System;
using static FinalMinute.Renderer;
namespace FinalMinute;
internal static class Hud
{
    private static void Label(string text,float x,float y,float size,float red=.9f,float green=.95f,float blue=.9f,float alpha=1)
    { Color(red,green,blue,alpha); PixelFont.Draw(text,x,y,size); }
    private static void Center(string text,float x,float y,float size,float red=.9f,float green=.95f,float blue=.9f,float alpha=1)
    { Color(red,green,blue,alpha); PixelFont.Center(text,x,y,size); }
    public static void Draw(Simulation s)
    {
        // Top bar + score: all text stays inside the fixed 16:9 viewport.
        Color(.018f,.038f,.048f,.92f); Rect(0,835,1600,65);
        Color(.27f,.86f,.65f); Rect(0,835,1600,3);
        Label("FINAL MINUTE",34,860,3.0f); Label("PENALTY SHOOTOUT",35,844,1.35f,.55f,.73f,.67f);
        Center("GOALS",710,878,1.4f,.55f,.73f,.67f); Center(s.Goals.ToString("00"),710,848,3.5f);
        Center("POINTS",890,878,1.4f,.55f,.73f,.67f); Center(s.Points.ToString("00"),890,848,3.5f,1,.77f,.36f);
        Label("SHOT",1240,870,1.4f,.55f,.73f,.67f); Label($"{Math.Min(s.Attempts + (s.Phase == Phase.Result || s.Phase == Phase.Finished ? 0 : 1),Simulation.MaxShots)} / {Simulation.MaxShots}",1240,848,2.2f);
        Label(s.Difficulty.ToString(),1410,860,2,.49f,.88f,.69f);
        for(int i=0;i<5;i++)
        {
            if(s.History[i]==Outcome.Goal || s.History[i]==Outcome.Bonus) Color(.25f,.88f,.60f);
            else if(s.History[i]==Outcome.Miss || s.History[i]==Outcome.Saved) Color(.95f,.36f,.29f);
            else Color(.3f,.39f,.37f);
            Circle(1054+i*28,862,7,16);
        }
        // Left briefing card.
        Color(.015f,.035f,.038f,.78f); Rect(24,450,246,155);
        Color(.28f,.88f,.68f); Rect(24,450,3,155);
        Label("MATCH CONDITIONS",42,577,1.6f,.48f,.75f,.66f);
        Label(s.Night?"NIGHT MATCH":"DAY MATCH",42,550,2.0f);
        Label("WIND",42,516,1.5f,.55f,.72f,.67f);
        Label($"{(s.Wind>=0?">":"<")} {Math.Abs(s.Wind):0.0} M/S",42,488,2,1,.78f,.37f);
        Label("CORNERS +2 POINTS",42,466,1.35f,.69f,.80f,.72f);
        // Right control briefing.
        Color(.015f,.035f,.038f,.78f); Rect(1330,450,246,155);
        Color(.28f,.88f,.68f); Rect(1573,450,3,155);
        Label("CONTROLS",1348,577,1.6f,.48f,.75f,.66f);
        Label("ARROWS / WASD",1348,550,1.55f); Label("AIM",1348,533,1.35f,.57f,.72f,.67f);
        Label("HOLD SPACE",1348,506,1.55f); Label("RELEASE TO SHOOT",1348,489,1.35f,.57f,.72f,.67f);
        Label("N DAY/NIGHT  P PAUSE",1348,469,1.15f,.57f,.72f,.67f);
        // Interactive target. The inner dot previews wind and power at impact.
        if(s.Phase==Phase.Ready)
        {
            float px=s.AimX+s.Wind*13, py=s.AimY+(s.Power-.55f)*80;
            Color(.12f,.94f,.70f,.27f); Circle(s.AimX,s.AimY,29);
            Color(.60f,1,.83f,.96f); Ring(s.AimX,s.AimY,23,23,2); Line(s.AimX-34,s.AimY,s.AimX-13,s.AimY,2); Line(s.AimX+13,s.AimY,s.AimX+34,s.AimY,2); Line(s.AimX,s.AimY-34,s.AimX,s.AimY-13,2); Line(s.AimX,s.AimY+13,s.AimX,s.AimY+34,2);
            Color(1,.77f,.32f); Circle(px,py,4,12);
        }
        // Bottom power and instructions.
        Color(.01f,.03f,.03f,.84f); Rect(24,22,525,103);
        Label("SHOT POWER",43,99,1.65f,.60f,.77f,.70f);
        Label($"{(int)(s.Power*100)} PCT",430,99,1.65f,1,.80f,.4f);
        Color(.13f,.21f,.19f); Rect(43,72,485,13);
        float fill=485*s.Power;
        Gradient(43,72,fill,13,new[]{.12f,.70f,.43f,1f},new[]{.75f,.94f,.34f,1f});
        Label(s.Phase==Phase.Ready ? (s.Charging?"RELEASE SPACE TO SHOOT":"AIM THEN HOLD SPACE") : (s.Phase==Phase.Flight ? "SHOT IN PROGRESS" : "SHOT COMPLETE"),43,42,1.7f);
        Color(.01f,.03f,.03f,.84f); Rect(1100,22,476,84);
        Label("M DIFFICULTY    N DAY/NIGHT",1120,76,1.45f);
        Label("P PAUSE    T NEW MATCH    ESC EXIT",1120,50,1.30f,.65f,.78f,.71f);
        if(s.Phase==Phase.Result)
        {
            string result=s.Outcome switch { Outcome.Goal=>"GOAL!",Outcome.Bonus=>"CORNER BONUS +2!",Outcome.Saved=>"SAVED!",_=>"MISSED!" };
            Color(.015f,.035f,.038f,.91f); Rect(510,690,580,94); Color(.27f,.86f,.65f); Rect(510,690,580,3);
            Center(result,800,735,3.1f,s.Outcome==Outcome.Saved||s.Outcome==Outcome.Miss?1f:.47f,s.Outcome==Outcome.Saved||s.Outcome==Outcome.Miss?.48f:1f,.5f);
            Center("NEXT SHOT IN A MOMENT  /  R TO CONTINUE",800,707,1.35f,.72f,.81f,.76f);
        }
        if(s.Phase==Phase.Finished || s.Paused)
        {
            Color(.01f,.02f,.025f,.75f); Rect(0,0,1600,900); Color(.03f,.08f,.08f,.98f); Rect(480,300,640,300);
            Color(.25f,.90f,.64f); Rect(480,597,640,3);
            if(s.Paused) { Center("PAUSED",800,500,4.8f); Center("PRESS P TO RESUME",800,420,2.2f,.6f,.84f,.73f); }
            else { Center("SHOOTOUT COMPLETE",800,518,3.4f); Center($"{s.Goals} / 5 GOALS",800,451,3.4f,.44f,.95f,.68f); Center($"{s.Points} POINTS",800,407,2.4f,1,.78f,.34f); Center("PRESS T FOR A NEW MATCH",800,347,1.7f,.68f,.82f,.75f); }
        }
    }
}
