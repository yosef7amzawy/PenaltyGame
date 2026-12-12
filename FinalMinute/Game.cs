using System;
using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
namespace FinalMinute;
public sealed class Game : GameWindow
{
    private readonly Simulation sim=new();
    private Renderer? renderer;
    private Stadium? stadium;
    private Actors? actors;
    private Phase previousPhase=Phase.Ready;
    public Game() : base(new GameWindowSettings { UpdateFrequency = 60 }, new NativeWindowSettings
    {
        ClientSize = new Vector2i(1280, 720),
        Title = "Final Minute | Penalty Shootout",
        API = ContextAPI.OpenGL,
        APIVersion = new Version(3, 3),
        Profile = ContextProfile.Compatability,
        Flags = ContextFlags.Default
    }) { VSync=VSyncMode.On; }
    protected override void OnLoad()
    {
        base.OnLoad(); renderer=new Renderer(); stadium=new Stadium(renderer); actors=new Actors(renderer);
        GL.ClearColor(.01f,.02f,.025f,1); SetViewport();
    }
    private void SetViewport()
    {
        // Letterboxing preserves the scene and hit-test coordinates when resized.
        int w=Math.Max(1,FramebufferSize.X),h=Math.Max(1,FramebufferSize.Y); float aspect=16f/9f;
        int vw=w, vh=(int)(w/aspect); if(vh>h){vh=h;vw=(int)(h*aspect);}
        GL.Viewport((w-vw)/2,(h-vh)/2,vw,vh);
    }
    protected override void OnFramebufferResize(FramebufferResizeEventArgs e) { base.OnFramebufferResize(e); SetViewport(); }
    protected override void OnFocusedChanged(FocusedChangedEventArgs e)
    {
        base.OnFocusedChanged(e);
        // Avoid a stuck charged shot when the window loses focus.
        if (!e.IsFocused) sim.CancelCharge();
    }
    protected override void OnKeyDown(KeyboardKeyEventArgs e)
    {
        base.OnKeyDown(e); if(e.Key==Keys.Space && !e.IsRepeat) sim.BeginCharge();
    }
    protected override void OnKeyUp(KeyboardKeyEventArgs e)
    {
        base.OnKeyUp(e);
        switch(e.Key)
        {
            case Keys.Space: sim.ReleaseShot(); break;
            case Keys.N: sim.Night=!sim.Night; break;
            case Keys.P: sim.TogglePause(); break;
            case Keys.M: sim.CycleDifficulty(); break;
            case Keys.R: sim.NextShot(); break;
            case Keys.T: sim.Restart(); break;
            case Keys.Escape: Close(); break;
        }
    }
    protected override void OnUpdateFrame(FrameEventArgs e)
    {
        base.OnUpdateFrame(e); float dt=(float)Math.Clamp(e.Time,0,.05); var kb=KeyboardState;
        float dx=(kb.IsKeyDown(Keys.Right)||kb.IsKeyDown(Keys.D)?1:0)-(kb.IsKeyDown(Keys.Left)||kb.IsKeyDown(Keys.A)?1:0);
        float dy=(kb.IsKeyDown(Keys.Up)||kb.IsKeyDown(Keys.W)?1:0)-(kb.IsKeyDown(Keys.Down)||kb.IsKeyDown(Keys.S)?1:0);
        if (dx != 0 && dy != 0) { dx *= .7071068f; dy *= .7071068f; }
        sim.MoveAim(dx,dy,dt); sim.Update(dt);
        if(!sim.Paused) actors?.Update(dt);
        if(previousPhase==Phase.Flight && sim.Phase==Phase.Result && (sim.Outcome==Outcome.Goal || sim.Outcome==Outcome.Bonus)) actors?.Celebrate(sim.BallX,sim.BallY);
        previousPhase=sim.Phase;
    }
    protected override void OnRenderFrame(FrameEventArgs e)
    {
        base.OnRenderFrame(e); GL.Clear(ClearBufferMask.ColorBufferBit);
        if(renderer!=null && stadium!=null && actors!=null){ stadium.Draw(sim); actors.DrawKeeper(sim); actors.DrawBall(sim); actors.DrawParticles(); renderer.Identity(); Hud.Draw(sim); }
        SwapBuffers();
    }
    protected override void OnUnload() { renderer?.Dispose(); base.OnUnload(); }
}
