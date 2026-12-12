using System;
namespace FinalMinute;
internal static class GameTests
{
    private static void Check(bool ok, string name) { if (!ok) throw new Exception("FAILED: " + name); Console.WriteLine("PASS " + name); }
    public static void Run()
    {
        Check(Simulation.Judge(300,500,800,350)==Outcome.Miss,"outside goal");
        Check(Simulation.Judge(800,450,800,350)==Outcome.Saved,"goalkeeper collision");
        Check(Simulation.Judge(515,590,800,350)==Outcome.Bonus,"corner bonus");
        Check(Simulation.Judge(650,520,800,350)==Outcome.Goal,"ordinary goal");
        Check(Simulation.Judge(560,635,800,350)==Outcome.Goal,"outside circular target is not bonus");
        var s = new Simulation(42); s.Paused=true; s.BeginCharge(); s.Update(.05f); Check(!s.Charging && s.Time==0,"pause blocks simulation");
        s.Paused=false; s.BeginCharge(); s.Update(.05f); s.TogglePause(); Check(!s.Charging && s.Power==.25f,"pausing cancels charge"); s.TogglePause();
        s.BeginCharge(); s.Update(.05f); s.CancelCharge(); s.ReleaseShot(); Check(s.Phase==Phase.Ready && s.Power==.25f,"cancel charge does not shoot");
        for (int shot=0;shot<5;shot++) { s.BeginCharge(); s.Update(.05f); s.ReleaseShot(); for(int i=0;i<100 && s.Phase==Phase.Flight;i++) s.Update(.05f); Check(s.Attempts==shot+1,"shot counted once " + (shot+1)); s.NextShot(); }
        Check(s.Phase==Phase.Finished,"five shot match ends"); s.Restart(); Check(s.Phase==Phase.Ready && s.Attempts==0 && s.Points==0,"restart resets match");
        Console.WriteLine("All simulation tests passed.");
    }
}
