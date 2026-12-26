using System;

public static class FarmChecks
{
    static int passed;
    static void Check(bool ok,string name)
    {
        if(!ok)throw new Exception(name);
        passed++;
    }
    public static void Main()
    {
        var f=FarmState.NewFarm();
        Check(f.plots.Count==6 && f.Level==1 && f.Used(true)==15,"fresh state");
        var plot=f.plots[0];
        f.Tend(plot,100);
        Check(plot.ready==220 && f.stock[0]==9,"plant");
        f.Tend(plot,110);
        Check(plot.ready==220 && f.stock[0]==9,"double plant");
        Check(f.Water(plot,120) && plot.ready==170,"water");
        Check(!f.Water(plot,130) && plot.ready==170,"repeat watering");
        f.stock[0]=35;f.Tend(plot,170);
        Check(plot.Ripe(170) && f.harvested==0,"full silo");
        f.stock[0]=9;f.Tend(plot,9999);
        Check(plot.seed==-1 && f.stock[0]==11 && f.harvested==1,"offline harvest");
        f.selected=4;f.Tend(plot,10000);
        Check(plot.seed==-1,"locked crop");
        var mill=new FarmState.Building{kind=0};
        f.Queue(mill,0);f.Queue(mill,1);f.Queue(mill,2);
        Check(mill.jobs.Count==2 && mill.jobs[1].end==120 && f.stock[1]==3,"queue");
        f.Collect(mill,59);Check(f.stock[5]==0,"too early");
        f.Collect(mill,60);Check(f.stock[5]==1 && mill.jobs.Count==1,"feed");
        var hen=new FarmState.Building{kind=1};
        f.Queue(hen,60);f.Queue(hen,61);Check(hen.jobs.Count==1 && f.stock[5]==0,"feed missing");
        f.Collect(hen,120);f.Collect(hen,120);Check(f.stock[6]==1,"egg once");
        Check(!f.Load() && !f.Deliver(),"no truck");
        f.truck=true;f.xp=125;
        Check(f.Load() && !f.Load(),"one load");
        int money=f.coins;
        Check(f.Deliver() && !f.Deliver() && f.coins==money+52 && f.deeds==1,"one payment");
        Console.WriteLine(passed+" checks passed");
    }
}
