using System;
using System.Collections.Generic;

// Times are UTC seconds. Production continues while the game is closed.
[Serializable]
public sealed class FarmState
{
    public static readonly string[] Goods = { "Wheat","Corn","Carrot","Tomato","Strawberry","Feed","Egg","Bread","Milk","Butter","Cheese","Wool","Bacon","Goat milk","Honey" };
    public static readonly int[] Prices = { 3,5,7,10,14,10,16,15,21,48,54,35,42,37,44 };
    public static readonly int[] CropLevel = { 1,2,3,4,5 };
    public static readonly int[] Seconds = { 120,300,600,1200,1800 };
    public static readonly int[] Yield = { 2,2,3,3,4 };
    public static readonly string[] Structures = { "FeedMill","Chicken","BakeryHut","Stall","Cow","Dairy","Sheep","Pig","Goat","Hive","Silo","AppleTree","Fence","Flowers","Field" };
    public static readonly int[] Unlock = { 3,3,4,4,6,7,8,9,10,10,1,10,1,1,1 };
    public static readonly int[] Cost = { 30,25,50,30,60,80,70,75,80,90,40,20,4,2,12 };

    [Serializable] public class Plot
    {
        public float x,z;
        public int seed=-1;
        public long ready;
        public bool watered;
        public bool Ripe(long now) => seed>=0 && ready<=now;
    }
    [Serializable] public class Building
    {
        public int kind, rotation, tier=1;
        public float x,z;
        public List<Job> jobs=new();
    }
    [Serializable] public class Job { public int product; public long end; }
    public List<Plot> plots=new();
    public List<Building> buildings=new();
    public int[] stock = {10,5,0,0,0,0,0,0,0,0,0,0,0,0,0};
    public int chapter, planted, wateredCount, cooked;
    public static readonly string[] Goals = { "Plant two beds","Water a bed","First harvest","Meet Pip","Fresh produce","Open a workshop","Make a product","Buy a truck","Supply the shop","Expand the farm" };
    public static readonly string[] Tips = {
        "Walk through the garden gate on the left. Use the hand beside two empty beds.",
        "Stand beside a growing plant and tap the watering can.",
        "Wait for a crop to ripen. Use the hand to pick it.",
        "Meet the customer at the farm road. Use the hand to serve their order.",
        "Harvest six beds in total. Replant using your stored crops.",
        "Open Farm, then Build. Place a feed mill, bakery or animal.",
        "Visit the new station. Start a job and collect the finished goods.",
        "Reach level 5 and buy a truck under Farm, Vehicles.",
        "Load at the parking bay and drive north to the town shop.",
        "Reach level 8. Save 300 coins, 3 deeds and 10 planks. Choose Expand land."
    };
    public static readonly int[] Targets = {2,1,1,1,6,1,1,1,1,1};
    public int Progress => chapter switch {
        0=>planted, 1=>wateredCount, 2 or 4=>harvested, 3=>sales,
        5=>buildings.Exists(b=>Product(b.kind)>=0)?1:0, 6=>cooked,
        7=>truck?1:0, 8=>deliveries, 9=>expanded?1:0, _=>0
    };
    public bool Ready => chapter>=0 && chapter<Goals.Length && Progress>=Targets[chapter];
    public void RestoreCounters()
    {
        int growing=0, watered=0;
        foreach(var plot in plots)
        {
            if(plot.seed<0)continue;
            growing++;
            if(plot.watered)watered++;
        }
        planted=Math.Max(planted,harvested+growing);
        wateredCount=Math.Max(wateredCount,watered);
    }
    public bool Claim()
    {
        if(!Ready)return false;
        coins+=25;xp+=10;chapter++;
        return true;
    }
    public int coins=100, xp, selected, harvested, sales, deliveries, deeds, boards, barn, silo;
    public bool expanded,truck,tractor,loaded,particles=true;
    public int cargoItem,cargoCount;
    public int Level => Math.Min(30,1+xp/30);
    public int Capacity(bool crops) => 40+20*(crops?silo:barn);
    public int Used(bool crops)
    {
        int total=0;
        for(int i=0;i<stock.Length;i++)if((i<5)==crops)total+=stock[i];
        return total;
    }
    public static FarmState NewFarm()
    {
        var farm=new FarmState();
        for(int j=0;j<3;j++)
            for(int i=0;i<2;i++)
                farm.plots.Add(new Plot{x=-3.5f-2.8f*i,z=2.45f+j*2.2f});
        return farm;
    }
    public string Tend(Plot p,long now)
    {
        if(p.seed<0)
        {
            if(Level<CropLevel[selected])return "Seed locked";
            if(stock[selected]<1)return "Buy seeds at the shop";
            stock[selected]--;planted++;
            p.seed=selected;p.watered=false;p.ready=now+Seconds[selected];
            return "Planted "+Goods[selected];
        }
        if(!p.Ripe(now))return "Still growing";
        int item=p.seed, amount=Yield[item];
        if(Used(true)+amount>Capacity(true))return "Silo full • sell or upgrade";
        stock[item]+=amount; harvested++;xp+=5;
        if(harvested%3==0)boards++;
        p.seed=-1;p.ready=0;p.watered=false;
        return "+"+amount+" "+Goods[item]+"   +5 XP";
    }
    public bool Water(Plot p,long now)
    {
        if(p.seed<0 || p.watered || p.Ripe(now))return false;
        p.watered=true;wateredCount++;
        p.ready=now+(p.ready-now)/2;
        return true;
    }
    public int Product(int kind,bool cheese=false)
    {
        switch(kind)
        {
            case 0:return 5;
            case 1:return 6;
            case 2:return 7;
            case 4:return 8;
            case 5:return cheese?10:9;
            case 6:return 11;
            case 7:return 12;
            case 8:return 13;
            case 9:return 14;
            default:return -1;
        }
    }
    public static string Recipe(int product) => product switch
    {
        5=>"1 wheat + 1 corn",7=>"2 wheat",9 or 10=>"2 milk",14=>"Flowers nearby",_=>"1 feed"
    };
    public string Queue(Building b,long now,bool cheese=false)
    {
        int product=Product(b.kind,cheese);
        if(product<0)return "No recipe";
        if(b.jobs.Count>=b.tier+1)return "Queue full";
        if(product==14)
        {
            if(!buildings.Exists(f=>f.kind==13 && Math.Abs(f.x-b.x)<=8 && Math.Abs(f.z-b.z)<=8))
                return "Plant flowers near the hive";
        }
        else if(product==5)
        {
            if(stock[0]<1 || stock[1]<1)return "Need wheat and corn";
            stock[0]--;stock[1]--;
        }
        else
        {
            int input=product==7?0:product==9||product==10?8:5;
            int amount=input==5?1:2;
            if(stock[input]<amount)return "Need "+Recipe(product);
            stock[input]-=amount;
        }
        long start=b.jobs.Count==0?now:Math.Max(now,b.jobs[b.jobs.Count-1].end);
        b.jobs.Add(new Job{product=product,end=start+60/b.tier});
        return Goods[product]+" queued";
    }
    public string Collect(Building b,long now)
    {
        if(b.jobs.Count==0 || b.jobs[0].end>now)return "Not ready";
        if(Used(false)>=Capacity(false))return "Barn full";
        int id=b.jobs[0].product;
        stock[id]++;b.jobs.RemoveAt(0);cooked++;xp+=6;
        return "Collected "+Goods[id];
    }
    // The previous buyer walks home as the next one comes down the lane.
    public float visitProgress;
    public bool orderPosted;
    public int requestedCrop;
    public int apples;
    [Serializable] public class TreePick { public string id; public long ready; }
    public List<TreePick> picks=new();

    public long TreeReady(string id)
    {
        if(picks!=null)foreach(var pick in picks)if(pick.id==id)return pick.ready;
        return 0;
    }
    public bool Gather(string id,bool fruit,long now)
    {
        if(TreeReady(id)>now)return false;
        picks??=new List<TreePick>();
        picks.RemoveAll(p=>p.id==id);
        picks.Add(new TreePick{id=id,ready=now+(fruit?180:300)});
        if(fruit)apples+=3;else boards++;
        xp+=2;
        return true;
    }
    public bool SellApples()
    {
        if(apples<3)return false;
        apples-=3;coins+=12;
        return true;
    }
    public bool PostOrder()
    {
        if(orderPosted || visitProgress<1)return false;
        requestedCrop=sales%Math.Min(Level,4);
        orderPosted=true;
        return true;
    }
    public int Request(bool delivery) => delivery ? deliveries%Math.Min(Level,5) : orderPosted ? requestedCrop : sales%Math.Min(Level,4);
    public int Quantity(bool delivery) => delivery ? 4 : 2;
    public string Sell(int item,int amount,int bonus=0)
    {
        if(amount<1 || stock[item]<amount)return "Need more "+Goods[item];
        if(item==0 && stock[0]==amount && coins+Prices[item]*amount+bonus<4)return "Keep one wheat";
        stock[item]-=amount;
        int value=amount*Prices[item]+bonus;
        coins+=value;xp+=bonus>0?10:1;
        return "+"+value+" coins";
    }
    public string Visitor()
    {
        if(!orderPosted || visitProgress<1)return "Wait for the visitor";
        int item=Request(false);
        if(stock[item]<2)return "Need 2 "+Goods[item];
        string result=Sell(item,2,7);sales++;
        orderPosted=false;visitProgress=0;
        if(sales%2==0)deeds++;
        return result;
    }
    public bool Load()
    {
        int item=Request(true);
        if(!truck || loaded || stock[item]<4)return false;
        stock[item]-=4;cargoItem=item;cargoCount=4;loaded=true;return true;
    }
    public bool Deliver()
    {
        if(!loaded || cargoCount!=4 || cargoItem!=Request(true))return false;
        coins+=cargoCount*Prices[cargoItem]+40;
        deliveries++;xp+=20;deeds++;loaded=false;cargoCount=0;
        return true;
    }
}
