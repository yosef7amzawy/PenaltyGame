using System;
using OpenTK.Graphics.OpenGL;
using static FinalMinute.Renderer;
namespace FinalMinute;
internal sealed class Stadium
{
    private readonly Renderer r;
    public Stadium(Renderer renderer) => r=renderer;
    public void Draw(Simulation s)
    {
        r.Identity();
        if(s.Night) Gradient(0,0,1600,900,new[]{.12f,.22f,.30f,1f},new[]{.025f,.045f,.11f,1f});
        else Gradient(0,0,1600,900,new[]{.63f,.79f,.81f,1f},new[]{.15f,.45f,.69f,1f});
        // Three independently moving clouds with layered translucency.
        for(int i=0;i<3;i++)
        {
            float x=((180+i*600+s.Time*(8+i*4))%1900)-150, y=750+i*33;
            Color(s.Night?.62f:1,s.Night?.73f:1,s.Night?.82f:1,s.Night?.08f:.24f);
            Ellipse(x,y,115,18); Ellipse(x+50,y+10,60,23); Ellipse(x-54,y+8,60,20);
        }
        // Distant stadium bowl, roof and successive tiers.
        Color(.025f,.055f,.075f); Rect(0,370,1600,380);
        Color(.065f,.10f,.13f); Rect(0,700,1600,30);
        Color(.18f,.25f,.27f); Rect(0,720,1600,5);
        for(int row=0;row<8;row++) { Color(.10f,.15f,.17f); Rect(0,405+row*36,1600,5); }
        // Colorful crowd; subtle animation makes the stands feel alive.
        GL.PointSize(4); GL.Begin(PrimitiveType.Points);
        for(int row=0;row<8;row++) for(int col=0;col<110;col++)
        {
            int n=(col*73+row*127)%17; float flicker=(float)Math.Sin(s.Time*(1+(n%3)*.15)+col*.3+row)*.035f;
            if(n<4) Color(.77f+flicker,.25f,.19f); else if(n<8) Color(.26f,.48f+flicker,.63f); else if(n<12) Color(.70f,.68f,.51f+flicker); else Color(.35f,.39f,.38f);
            GL.Vertex2(7+col*15+(row%2)*7,415+row*36+(n%4)*3);
        }
        GL.End();
        // Architectural fascia and LED advertising boards.
        Color(.025f,.047f,.052f); Rect(0,362,1600,51);
        Color(.12f,.72f,.57f); Rect(0,406,1600,3);
        for(int i=0;i<8;i++) { Color(i%2==0?.04f:.07f,.13f,.15f); Rect(i*205,367,198,32); Color(.28f,.83f,.67f,.65f); PixelFont.Center(i%2==0?"FINAL MINUTE":"THE BEAUTIFUL GAME",i*205+99,378,1.4f); }
        // Floodlights and soft beams.
        foreach(int x in new[]{90,1510})
        {
            Color(.12f,.17f,.18f); Rect(x-7,688,14,100);
            if(s.Night){ Color(.9f,.95f,.72f,.035f); Tri(x,805,x-280,390,x+280,390); Color(.96f,.94f,.69f,.08f); Ellipse(x,805,83,45); }
            Color(.16f,.21f,.22f); Rect(x-63,782,126,34);
            for(int j=0;j<8;j++){Color(s.Night?1f:.54f,s.Night?.94f:.59f,s.Night?.72f:.58f); Rect(x-55+j*14,789,9,18);}
        }
        // Waving flags demonstrate a shear matrix in the vertex shader.
        for(int i=0;i<4;i++)
        {
            float x=190+i*405, shear=(float)Math.Sin(s.Time*3+i)*.25f+s.Wind*.035f;
            Color(.7f,.75f,.73f); Line(x,690,x,774,2);
            r.Shear(x,755,shear); Color(i%2==0?.92f:.16f,i%2==0?.31f:.65f,.27f); Tri(0,16,55,4,0,-9); r.Identity();
        }
        // Perspective pitch, striping, penalty box and grass strokes.
        Gradient(0,0,1600,370,new[]{.025f,.21f,.13f,1f},new[]{.12f,.39f,.22f,1f});
        for(int i=0;i<8;i++)
        {
            float x=i*250-200; Color(.11f,.39f,.23f,.26f);
            GL.Begin(PrimitiveType.TriangleStrip); GL.Vertex2(x,0);GL.Vertex2(x+135,0);GL.Vertex2(800+(x-800)*.60f,370);GL.Vertex2(800+(x+135-800)*.60f,370);GL.End();
        }
        Color(.68f,.81f,.68f,.58f); Polyline(new[]{0f,198f,325f,305f,1275f,305f,1600f,198f},3);
        Color(.72f,.84f,.70f,.7f); Ellipse(800,84,25,7); 
        Color(.82f,.94f,.80f,.10f);
        for(int i=0;i<65;i++){float x=(i*97)%1600, y=(i*47)%280; Line(x,y,x+4,y+2,1);}
        DrawGoal(s.Time);
    }
    private static void DrawGoal(float time)
    {
        const float l=440, rr=1160, b=315, t=655;
        // Recessed goal back gives the flat scene depth; net uses alpha blending.
        Color(.015f,.035f,.04f,.35f); Rect(l+8,b,rr-l-16,t-b);
        Color(.75f,.88f,.82f,.25f);
        for(float x=l+12;x<rr;x+=36) Line(x,b,x,t,1);
        for(float y=b+20;y<t;y+=27) Line(l,y,rr,y,1);
        Color(.03f,.08f,.08f,.65f); Rect(l-9,b-5,20,t-b+20);Rect(rr-10,b-5,20,t-b+20);Rect(l-9,t-5,rr-l+19,20);
        Color(.73f,.80f,.76f); Rect(l-5,b,13,t-b+13);Rect(rr-8,b,13,t-b+13);Rect(l-5,t,rr-l+10,13);
        Color(.98f,1f,.94f); Rect(l-5,b,4,t-b+13);Rect(rr-8,b,4,t-b+13);Rect(l-5,t+8,rr-l+10,5);
        // Corner targets: explicitly match the bonus collision zones.
        foreach(float x in new[]{l+75,rr-75})
        {
            Color(.98f,.69f,.23f,.16f); Circle(x,t-65,57+(float)Math.Sin(time*2)*3);
            Color(.99f,.75f,.32f,.78f); Ring(x,t-65,49,49,2);
            Color(1,.85f,.50f,.65f); Ring(x,t-65,31,31,1);
            Color(1,.84f,.50f,.9f); PixelFont.Center("+2",x,t-69,1.5f);
        }
    }
}
