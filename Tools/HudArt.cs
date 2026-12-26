using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

public static class HudArt
{
    static Graphics g;
    static string ink="512E27", white="FFF6DB", red="F35D39", blue="50B2EB", gold="FFC335", green="8DDD36";
    static Color C(string c){ return ColorTranslator.FromHtml("#"+c); }
    static void Draw(GraphicsPath p,string c,int width=5,string edge=null){
        using(p) using(var brush=new SolidBrush(C(c))) using(var pen=new Pen(C(edge??ink),width)){
            pen.LineJoin=LineJoin.Round;
            g.FillPath(brush,p);
            if(width>0)g.DrawPath(pen,p);
        }
    }
    static void Oval(string c,int x,int y,int w,int h,int line=5,string edge=null){
        var p=new GraphicsPath();p.AddEllipse(x,y,w,h);Draw(p,c,line,edge);
    }
    static GraphicsPath Rounded(int x,int y,int w,int h,int d){
        var p=new GraphicsPath();
        p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);
        p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);p.CloseFigure();return p;
    }
    static void R(string c,int x,int y,int w,int h,int d=12,int line=5){
        Draw(Rounded(x,y,w,h,d),c,line);
    }
    static void P(string c,params int[] a){
        var p=new GraphicsPath();Point[] q=new Point[a.Length/2];
        for(int i=0;i<q.Length;i++)q[i]=new Point(a[i*2],a[i*2+1]);
        p.AddPolygon(q);Draw(p,c);
    }
    static void Panel(string a,string b,string edge,bool wood=false){
        using(var p=Rounded(5,5,118,118,48))
        using(var fill=new LinearGradientBrush(new Rectangle(0,0,128,128),C(a),C(b),90f)){
            g.FillPath(fill,p);g.SetClip(p);
            if(wood) for(int i=0;i<6;i++)g.DrawBezier(new Pen(Color.FromArgb(46,79,28,5),3),0,23*i,48,23*i+11,70,23*i-8,128,23*i);
            g.DrawPath(new Pen(Color.FromArgb(130,255,242,188),4),Rounded(10,10,108,105,41));
            g.ResetClip();g.DrawPath(new Pen(C(edge),8),p);
        }
    }
    public static void Generate(string path){
        foreach(string name in "Wood Cream Go Reward Dark Track Fill Coin Gem Portrait Gear Pin Bag Farm Shop Orders Truck Sprout Hand Water Run Gift Cup Stick Knob".Split(' ')){
            using(var bmp=new Bitmap(128,128)){
                using(g=Graphics.FromImage(bmp)){
                    g.SmoothingMode=SmoothingMode.AntiAlias;
                    switch(name){
                    case "Wood":Panel("DA9853","944522","62321D",true);break;
                    case "Cream":Panel("FFF8DC","FFD694","93461E");break;
                    case "Go":Panel("ACEB36","46AD0C","306010");break;
                    case "Reward":Panel("FFE868","FF9C09","B35612");break;
                    case "Dark":Panel("49546A","243042","192332");break;
                    case "Track":Panel("493827","342320","2F241F");break;
                    case "Fill":Panel("B5F53B","6CBF0B","51970E");break;
                    case "Coin":Oval("F39408",9,9,110,110);Oval("FFDE48",20,18,88,88,6,"FFB11F");P("FFF186",64,31,73,52,97,55,79,72,85,94,64,81,44,94,48,72,31,55,55,52);break;
                    case "Gem":P("2476E9",7,48,31,17,96,17,121,48,64,112);P("85EEFF",7,48,31,17,96,17,121,48);P(blue,39,48,64,17,88,48,64,112);break;
                    case "Portrait":
                        Oval("8DD9FF",6,6,116,116,7,white);Oval(ink,25,23,79,76);
                        Oval("FFBB88",24,38,80,71);Oval(ink,31,22,50,29,0);Oval(ink,66,27,33,26,0);
                        foreach(int x in new[]{44,78}){Oval(ink,x,63,8,14,0);Oval("FA886F",x-4,79,16,7,0);}
                        g.DrawArc(new Pen(C(ink),4),55,77,18,13,0,180);break;
                    case "Gear":
                        for(int i=0;i<8;i++){g.TranslateTransform(64,64);g.RotateTransform(i*45);R(white,-11,-54,22,36,8,0);g.ResetTransform();}
                        Oval(white,21,21,86,86,0);Oval("44526A",45,45,38,38,0);break;
                    case "Pin":Oval(green,7,79,114,39);P(red,28,58,99,58,64,112);Oval(red,25,8,78,77);Oval(white,48,29,33,33,0);break;
                    case "Bag":R(wood,40,12,48,46);R("C14B25",18,32,92,82,29);R("FFAB4B",14,29,100,50,26);R(gold,53,62,22,27);break;
                    case "Farm":case "Shop":
                        R(white,23,49,83,64);R(blue,50,66,30,47);
                        if(name=="Farm"){P(red,5,58,64,10,123,58);R(gold,54,36,20,17,6);}
                        else for(int j=0;j<5;j++)R(j%2==0?red:white,10+21*j,25,23,39,15,3);break;
                    case "Orders":R("C28144",23,14,82,104);R(white,31,25,66,84,8,2);R(gold,46,9,36,24);P(green,38,69,48,57,60,68,81,43,91,53,61,89);break;
                    case "Truck":R(gold,9,32,68,62);R("FF9923",74,46,44,48);R(blue,78,49,34,23,8,3);foreach(int x in new[]{22,79}){Oval("354254",x,81,31,31);Oval(white,x+8,89,14,14,0);}break;
                    case "Sprout":R(ivy,60,42,10,65,8,3);Oval(green,8,18,56,42);Oval("65C733",66,12,53,47);Oval(wood,18,87,93,28);break;
                    case "Hand":R(white,29,49,79,69,45);for(int j=0;j<4;j++)R(white,31+j*20,12+Math.Abs(j-1)*8,21,66,20,3);P(white,41,84,21,57,9,71,37,106);R(white,32,64,72,30,8,0);break;
                    case "Water":Oval(blue,20,20,60,65);Oval("293744",30,30,40,42,1);P(blue,73,77,112,41,120,55,79,103);R(blue,14,53,75,57,25);break;
                    case "Run":Oval(white,65,7,30,30);P(white,59,35,79,41,94,60,112,47,119,59,92,80,74,65,67,78,92,103,79,116,49,88,21,112,9,101,43,68,49,55,25,65,18,51);break;
                    case "Gift":Oval(red,22,11,41,35);Oval(red,64,11,41,35);R(red,18,46,92,68);R(gold,12,34,104,27);R(gold,53,34,22,79);break;
                    case "Cup":Oval(gold,10,21,109,55);R(gold,54,58,20,49);R(gold,29,11,70,71,43);R(wood,32,99,64,17);break;
                    case "Stick":Oval("344522",4,4,120,120,4,white);for(int j=0;j<4;j++){g.TranslateTransform(64,64);g.RotateTransform(j*90);P(white,-10,-41,0,-52,10,-41);g.ResetTransform();}break;
                    case "Knob":Oval("F6E8CD",5,5,118,118,5,white);break;
                    }
                }
                bmp.Save(Path.Combine(path,name+".png"),ImageFormat.Png);
            }
        }
    }
    const string wood="BC7036",ivy="539631";
}
