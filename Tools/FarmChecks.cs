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
        var farm=FarmState.NewFarm();
        Check(!farm.Claim(),"early claim");
        farm.Tend(farm.plots[0],0);farm.Tend(farm.plots[1],0);
        Check(farm.Claim() && !farm.Claim() && farm.coins==125,"plant reward once");
        farm.Water(farm.plots[0],1);
        Check(farm.Claim() && !farm.Claim(),"water objective");
        farm.Tend(farm.plots[0],130);
        Check(farm.Claim() && !farm.Claim(),"harvest objective");
        farm.visitProgress=1;farm.PostOrder();farm.Visitor();
        Check(farm.Claim() && !farm.Claim(),"visitor objective");
        farm.harvested=6;
        Check(farm.Claim() && !farm.Claim(),"six harvests");
        var mill2=new FarmState.Building{kind=0};
        farm.buildings.Add(mill2);
        Check(farm.Claim() && !farm.Claim(),"workshop objective");
        farm.Queue(mill2,0);farm.Collect(mill2,600);
        Check(farm.Claim() && !farm.Claim(),"production objective");
        farm.truck=true;
        Check(farm.Claim() && !farm.Claim(),"truck objective");
        farm.deliveries=1;
        Check(farm.Claim() && !farm.Claim(),"delivery objective");
        farm.expanded=true;
        Check(farm.Claim() && !farm.Claim() && farm.chapter==10,"chapter ending");
        var legacy=FarmState.NewFarm();
        legacy.plots[0].seed=0;legacy.plots[1].seed=1;legacy.plots[1].watered=true;
        legacy.RestoreCounters();legacy.RestoreCounters();
        Check(legacy.planted==2 && legacy.wateredCount==1 && legacy.Claim() && legacy.Claim(),"existing crop credit");
        var visit=FarmState.NewFarm();
        Check(!visit.PostOrder() && !visit.Visitor().StartsWith("+") && visit.sales==0,"early serve rejected");
        visit.visitProgress=1;
        Check(visit.PostOrder() && !visit.PostOrder(),"arrival once");
        Check(visit.Visitor().StartsWith("+") && !visit.orderPosted && visit.visitProgress==0,"leaves after sale");
        Check(!visit.Visitor().StartsWith("+") && visit.sales==1,"no double sale");
        visit.visitProgress=1;visit.PostOrder();visit.xp=90;
        Check(visit.Request(false)==0,"order stays fixed while leveling");
        visit.stock[0]=0;
        Check(!visit.Visitor().StartsWith("+") && visit.orderPosted,"wait for missing goods");
        Check(visit.Gather("apple",true,20) && !visit.Gather("apple",true,199) && visit.apples==3,"fruit timeout");
        Check(visit.SellApples() && !visit.SellApples(),"no double apple payment");
        Check(visit.Gather("apple",true,200),"fruit regrows");
        Check(visit.Gather("oak",false,35) && !visit.Gather("oak",false,334) && visit.boards==1,"plank timeout");
        Check(visit.Gather("oak",false,335) && visit.boards==2,"timber regrows");
        Console.WriteLine(passed+" checks passed");
    }
}
