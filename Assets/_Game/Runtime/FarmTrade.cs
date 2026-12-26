using UnityEngine;

public sealed partial class ConnectedWorld
{
    void Buildings(int page)
    {
        Open("Your buildings",data.buildings.Count==0?"Build your first structure in the farm menu.":"Select an animal or building to manage it.");
        for(int i=page*10;i<Mathf.Min(data.buildings.Count,page*10+10);i++)
        {
            var b=data.buildings[i];
            string status=b.jobs.Count>0?"   •   "+Remaining(b.jobs[0].end):"";
            Option((i+1)+". "+FarmState.Structures[b.kind]+status,()=>Production(b),b.jobs.Count>0 && b.jobs[0].end<=Now);
        }
        cell=10;Option(page==0?"Build":"Previous",()=>{if(page>0)Buildings(page-1);else Catalogue(0);});
        if(data.buildings.Count>(page+1)*10)Option("Next",()=>Buildings(page+1));
        else Option("Farm",Farm);
    }
    void Production(FarmState.Building b)
    {
        int item=data.Product(b.kind);
        string status=item<0?"Farm facility":FarmState.Recipe(item)+"   •   "+(60/b.tier)+" seconds   •   "+b.jobs.Count+" / "+(b.tier+1)+" slots";
        Open(FarmState.Structures[b.kind],status);
        if(item>=0)
        {
            Option((Animal(b.kind)?"Feed for ":"Make ")+FarmState.Goods[item],()=>Enqueue(b,false),true);
            if(b.kind==5)Option("Make cheese",()=>Enqueue(b,true));
            Option("Collect",()=>{
                var msg=data.Collect(b,Now);Production(b);Commit(msg);
                if(msg.StartsWith("Collected"))Burst(At(b),1);
            },true);
            if(b.tier<3)Option("Upgrade • "+(b.tier*50)+" coins",()=>{
                if(data.coins<b.tier*50){Notify("Not enough coins");return;}
                data.coins-=b.tier*50;b.tier++;Production(b);Commit("Faster production • extra slot");
            });
            Option("Refresh queue",()=>Production(b));
            for(int i=0;i<b.jobs.Count;i++)
            {
                var job=b.jobs[i];
                Label(panel,FarmState.Goods[job.product]+"   "+Remaining(job.end),(i%2==0?-170:170),-146-i/2*52,312,48,21,Cocoa);
            }
        }
        if(b.kind==3)Option("List goods for visitors",()=>SellPage(0,true));
        if(b.kind==10)Option("Storage",Storage);
        if(b.kind==11)Option("Find ripe apples",()=>GuideTo(2));
        Option("Move or rotate",()=>Build(b.kind,b));
        Option("All buildings",()=>Buildings(0));
    }
    void Enqueue(FarmState.Building b,bool cheese)
    {
        string message=data.Queue(b,Now,cheese);Production(b);Commit(message);
    }
    void Shop()
    {
        Open("Farm supplies",data.coins+" coins   •   Buy one seed or sell surplus goods");
        for(int i=0;i<5;i++)
        {
            int id=i;int price=FarmState.Prices[id]+4;
            Option(FarmState.Goods[id]+"   •   "+price+" coins",()=>{
                if(data.Level<FarmState.CropLevel[id]){Notify("Needs level "+FarmState.CropLevel[id]);return;}
                if(data.Used(true)>=data.Capacity(true)){Notify("Silo full");return;}
                if(data.coins<price){Notify("Not enough coins");return;}
                data.coins-=price;data.stock[id]++;Shop();Commit("Bought "+FarmState.Goods[id]);
            });
        }
        Option("Sell goods",()=>SellPage(0,false),true);
        Option("Vehicles",Truck);Option("Orders",Orders);
        Option("Sell 3 apples • 12 coins",()=>{if(!data.SellApples()){Notify("Gather three apples first");return;}Shop();Commit("Sold apples • +12 coins");});
        if(data.stock[0]==0 && data.coins<7 && data.Used(true)<data.Capacity(true))
            Option("Free recovery wheat",()=>{data.stock[0]=1;Close();Commit("One starter wheat");},true);
    }
    void SellPage(int page,bool stall)
    {
        Open(stall?"Roadside stand":"Sell goods",data.coins+" coins   •   Tap to sell one item"+(stall?" to a visitor":""));
        for(int i=page*10;i<Mathf.Min(page*10+10,data.stock.Length);i++)
        {
            int id=i;
            Option(FarmState.Goods[id]+"  x"+data.stock[id]+"   /   "+(FarmState.Prices[id]+(stall?2:0))+" coins",
                ()=>{var msg=data.Sell(id,1,stall?2:0);SellPage(page,stall);Commit(msg);},data.stock[id]>0);
        }
        cell=10;Option("Shop",Shop);Option(page==0?"More goods":"Back",()=>SellPage(1-page,stall));
    }
    bool waitingForOrder;
    UnityEngine.UI.Text journeyLabel;
    void Orders()
    {
        if(!data.orderPosted)
        {
            Open("On the way",visitor.name+" will place an order on arrival.");
            waitingForOrder=true;
            journeyLabel=Label(panel,"Walking from town",0,46,664,116,24,Cocoa);
            cell=4;
            Option("Find meeting point",()=>GuideTo(1),true);
        }
        else
        {
            int item=data.requestedCrop;
            Open(visitor.name+"   •   Farm order",Greetings[data.sales%3]);
            Label(panel,"Bring 2 "+FarmState.Goods[item]+" for "+(2*FarmState.Prices[item]+7)+" coins\nIn your bag   "+data.stock[item]+" / 2",0,47,663,115,25,Cocoa);
            cell=4;
            Option("Serve "+visitor.name,()=>{
                if(Vector3.Distance(Feet,MeetingPoint)>3){GuideTo(1);return;}
                var customer=visitor;
                int before=data.sales;
                string message=data.Visitor();
                if(before==data.sales){Notify(message+" • use Seeds or Shop");return;}
                Close();guideMode=0;
                Burst(customer.position,1);
                Commit(customer.name+" heads home   •   "+message);
            },true);
            Option("Find "+visitor.name,()=>GuideTo(1));
        }
        Option("Delivery truck",Truck);Option("Shop",Shop);Option("Map",Map);
    }
    void Truck()
    {
        Open("Vehicles",data.loaded?"Cargo: "+data.cargoCount+" "+FarmState.Goods[data.cargoItem]+"   •   Drive to the shop":"Collect 4 "+FarmState.Goods[data.Request(true)]+" and load at farm parking");
        if(driving)
        {
            Option("Exit vehicle",()=>Ride(false));
            if(!usingTractor)Option("Deliver",Delivery,true);
        }
        else
        {
            if(!data.truck)Option("Truck • Lv 5 • 100 coins",()=>BuyVehicle(false));
            else Option("Drive truck",()=>Ride(false),true);
            if(!data.tractor)Option("Tractor • Lv 15 • 300 coins",()=>BuyVehicle(true));
            else Option("Drive tractor",()=>Ride(true));
        }
        if(!data.loaded)Option("Load truck",()=>{
            if(!data.truck){Notify("Buy a truck first");return;}
            if(Vector3.Distance(truckModel.position,Parking)>6 || Vector3.Distance(Feet,Parking)>6){Notify("Bring truck to farm parking");return;}
            if(!data.Load()){Notify("Missing produce");return;}
            Truck();Commit("Truck loaded");
        });
        Option("Orders",Orders);
        if(!driving && data.truck)Option("Return truck to parking",()=>{
            truckModel.position=Parking;Close();Notify("Truck at farm parking");
        });
    }
    void BuyVehicle(bool tractor)
    {
        int price=tractor?300:100;
        if(data.Level<(tractor?15:5) || data.coins<price){Notify("Level or coins too low");return;}
        data.coins-=price;
        if(tractor){data.tractor=true;tractorModel=Model("Tractor",new Vector3(5,.05f,-3));}
        else{data.truck=true;truckModel=Model("Truck",Parking);}
        Truck();Commit("Vehicle ready at farm");
    }
    void Ride(bool tractor)
    {
        if(driving)
        {
            driving=false;farmer.gameObject.SetActive(true);
            player.radius=.38f;
            player.Move(Quaternion.Euler(0,yaw,0)*Vector3.right*1.9f);
            Close();return;
        }
        vehicle=tractor?tractorModel:truckModel;
        if(!vehicle || Vector3.Distance(vehicle.position,Feet)>4){Notify(tractor?"Go to tractor beside parking":"Stand beside the truck");return;}
        usingTractor=tractor;driving=true;farmer.gameObject.SetActive(false);
        player.radius=.79f;
        player.Move(vehicle.position-Feet);
        Close();Notify("Drive with movement controls • hand to exit");
    }
    void Delivery()
    {
        if(!data.loaded){Notify("Load 4 "+FarmState.Goods[data.Request(true)]+" at farm parking");return;}
        if(!truckModel || Vector3.Distance(truckModel.position,ShopDoor)>6 || Vector3.Distance(Feet,ShopDoor)>6)
        {Notify("Bring the truck to the striped shop in town");return;}
        if(!data.Deliver())return;
        Close();Burst(Feet,1);Commit("Delivered • coins, 20 XP and a deed");
    }
}
