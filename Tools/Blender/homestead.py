"""Additional modules, executed by village.py after the original palette is built."""
def limb(a,bp,r,q,c):
    axis=Vector(bp)-Vector(a)
    b.ops.mesh.primitive_cone_add(vertices=7,radius1=r,radius2=q,depth=axis.length)
    o=add(b.context.object,c,*((Vector(a)+Vector(bp))*.5))
    o.rotation_euler=axis.to_track_quat('Z','Y').to_euler()

def canopy(center,r,greens):
    # Overlapping asymmetric lobes with darker undergrowth and sunlit tips.
    for i in range(5):
        a=2.4*i+center[2]
        d=0 if i==0 else .64*r
        size=r if i==0 else r*(.48+.065*i)
        offset=Vector((d*m.cos(a),d*m.sin(a),r*(i-2)*.145))
        b.ops.mesh.primitive_ico_sphere_add(subdivisions=2,radius=size)
        o=add(b.context.object,greens[0 if i<2 else 1 if i<4 else 2],*(Vector(center)+offset))
        for v in o.data.vertices:
            v.co*=1+.085*m.sin(6*v.co.x+3*v.co.y+i)*m.cos(4*v.co.z)
            v.co.z*=.94
for apple in (False,True):
    rng.seed(17 if apple else 82)
    bark='78452C'
    greens=('285F35','498735','77AB3B') if apple else ('275F47','488C48','699F4A')
    top=4.2 if apple else 5.55
    for i in range(6):
        a=i*m.pi/3
        limb((0,0,.43),(.73*m.sin(a),.73*m.cos(a),.015),.18,.037,bark)
    limb((0,0,0),(.09,0,1.42),.32,.215,bark)
    limb((.09,0,1.34),(-.17,.06,2.68),.227,.14,bark)
    limb((-.17,.06,2.55),(.08,0,top),.15,.045,bark)
    for j in range(12):
        a=j*2.4
        z=1.28+j*(top-1.85)/12
        d=(1.64 if apple else 1.47)*(1-(j/13)**3)
        joint=(d*.57*m.sin(a),d*.57*m.cos(a),z+.43)
        tip=(d*m.sin(a),d*m.cos(a),z+1.12+rng.uniform(-.18,.18))
        limb((0,0,z),joint,.129,.081,bark)
        limb(joint,tip,.09,.025,bark)
        limb(joint,(tip[0]-.25,tip[1]+.29,tip[2]-.11),.07,.026,bark)
        canopy(tip,rng.uniform(.76,.97),greens)
        if apple and j<9:
            for dx in (-.25,.27):
                ball('E43A1C',tip[0]+dx,tip[1],tip[2]-.97,.147,.147,.157)
    save('AppleTree' if apple else 'Tree')

for crop in ['Wheat','Corn','Carrot','Tomato','Strawberry']:
    for j in range(5):
        a=2.4*j;x=.34*m.sin(a);y=.34*m.cos(a)
        h={'Wheat':.88,'Corn':1.24,'Carrot':.43,'Tomato':.74,'Strawberry':.44}[crop]+rng.uniform(-.07,.1)
        limb((x,y,0),(x,y,h),.033,.016,ivy)
        for side in (-1,1):
            ball(fern if side>0 else ivy,x+side*.1,y,h*.53,.075,.057,.23,side*.68)
        if crop=='Wheat':
            for k in range(3):ball(gold,x,y,h+k*.09,.068,.067,.099)
        elif crop=='Corn':ball(gold,x+.08,y,h*.8,.09,.09,.25,.31)
        elif crop=='Carrot':post('F27E20',x,y,.085,.05,.24,.124)
        else:ball(tile,x,y-.07,h*.81,.126,.12,.125)
    save(crop)

for animal in ['Chicken','Cow','Sheep','Pig','Goat','Hive']:
    if animal=='Hive':
        for i in range(5):post(gold,0,0,.21+i*.24,.71-i*.068,.24)
        ball(shade,0,-.63,.44,.16,.1,.14)
    else:
        skin='FF999A' if animal=='Pig' else cream
        ball(skin,0,0,.71,.57,.84,.52);ball(skin,0,-.68,1,.46,.44,.45)
        for i in (-1,1):
            for k in (-1,1):limb((i*.28,k*.43,.02),(i*.28,k*.43,.56),.086,.12,wood)
            ball(shade,i*.195,-1.08,1.08,.05,.055,.072)
            if animal!='Chicken':ball(wood,i*.43,-.61,1.22,.18,.115,.082,i*.6)
            if animal in ('Cow','Goat'):post(stone,i*.25,-.58,1.46,.09,.32,.016)
            if animal=='Cow':ball(shade,i*.49,.14,.82,.107,.35,.27)
        if animal=='Chicken':
            ball(tile,0,-.7,1.46,.13,.24,.16);ball(gold,0,-1.12,.94,.16,.18,.08)
        else:ball('FFAD98',0,-1.07,.864,.25,.145,.14)
        if animal=='Sheep':
            for i in range(10):ball(cream,.42*m.sin(i*2.4),.58*m.cos(i*2.4),.91,.28,.28,.32)
    save(animal)
for key in ['Truck','Tractor']:
    truck=key=='Truck'
    box(shade,0,0,.51,1.76,3.63,.32)
    box(gold if truck else fern,0,-1,1.05,1.91,1.76,1.11,.18)
    box(glass,0,-.9,1.83,1.74,1.22,.78,.14)
    box(cream,0,-.87,2.27,1.98,1.49,.19,.08)
    if truck:
        box(cream,0,1,1.49,1.98,2.05,1.89,.15)
        box(aqua,0,2.03,1.5,1.71,.05,1.53)
    else:box(fern,0,.84,.91,1.46,1.59,.63)
    for side in (-1,1):
        for k in (-1,1):
            r=.43 if truck or k==-1 else .64
            post('323044',side*.92,k*1.13,r,r,.32).rotation_euler.y=m.pi/2
            post(cream,side*1.09,k*1.13,r,r*.49,.04).rotation_euler.y=m.pi/2
        ball(cream,side*.59,-1.86,1,.18,.07,.18)
    save(key)
for key,c in [('FeedMill',wood),('BakeryHut',tile),('Dairy',blue),('Stall',fern)]:
    box(cream,0,0,.79,2.3,1.78,1.58,.1)
    for i in (-1,1):box(c,i*.66,0,1.95,1.64,2.24,.21,.08,i*.52)
    box(wood,0,-.93,.65,1.86,.19,1.19)
    box(shade,0,-1.04,.94,1.44,.14,.52)
    box(gold,0,-1.14,.62,1.91,.43,.11)
    if key=='FeedMill':
        for i in (0,1):box(cream,0,-1.18,1.62,.19,.09,1.91,.03,i*m.pi/2+.6)
        ball(wood,0,-1.25,1.62,.18,.11,.18)
    save(key)
post('D75439',0,0,1.58,1.13,3.16)
for h in (.2,1.4,2.99):post(cream,0,0,h,1.17,.13)
post(blue,0,0,3.61,1.31,.93,.07);save('Silo')
# Each span has exactly one post at its start. Adjacent spans share the join.
for z in (.36,.8):box('E5A555',1,0,z,1.96,.135,.155,.025)
box('CB8844',0,0,.54,.21,.21,1.08,.035)
box('F7BE70',0,0,1.08,.26,.26,.1,.03)
save('Rail')
for z in (.32,.82):box(wood,1,0,z,1.76,.12,.14,.03)
for x in (.2,1.8):box(wood,x,0,.57,.12,.13,.67,.02)
box(cream,1,-.09,.57,1.68,.065,.105,.015,-.29)
save('SwingGate')

def export_resident(name):
    # Split the chunky character at its joints, preserving the atlas and metre scale.
    torso = parts[8:10]
    head = parts[10:]
    if name in ('Pip','Mira'):
        torso.append(head.pop())
    groups = [('Body',torso,(0,0,.38)),('Head',head,(0,0,.76))]
    for i,sign in enumerate((-1,1)):
        groups.append(('Leg'+str(i),parts[4*i:4*i+2],(sign*.145,0,.355)))
        groups.append(('Arm'+str(i),parts[4*i+2:4*i+4],(sign*.28,0,.68)))
    assembled=[]
    for key,items,pivot in groups:
        b.ops.object.select_all(action='DESELECT')
        for obj in items:obj.select_set(True)
        b.context.view_layer.objects.active=items[0]
        b.ops.object.join()
        obj=b.context.object
        obj.name=name+key
        b.ops.object.transform_apply(location=True,rotation=True,scale=True)
        obj.data.transform(__import__('mathutils').Matrix.Translation(-Vector(pivot)))
        obj.location=pivot
        obj.modifiers.new('Triangles','TRIANGULATE')
        b.ops.object.modifier_apply(modifier='Triangles')
        assembled.append(obj)
    b.ops.object.select_all(action='DESELECT')
    for obj in assembled:obj.select_set(True)
    target=out.parent/'Resources'/'Homestead'/(name+'.fbx')
    b.ops.export_scene.fbx(filepath=str(target),use_selection=True,bake_anim=False,bake_space_transform=True,apply_scale_options='FBX_SCALE_ALL')
    parts.clear()

for name,skin,hair,shirt in [('Pip','F6B884','713921',aqua),('Mira','BB7148','352539','D65162'),('Otis','EEAB75','F3E4D6',ivy)]:
    ink='323044'
    for sign in (-1,1):
        x=sign*.145
        ball(shade,x,-.06,.105,.14,.19,.11)
        ball(blue,x,0,.245,.134,.14,.18)
        ball(shirt,sign*.298,0,.57,.108,.128,.17,-sign*.26)
        ball(skin,sign*.336,-.045,.425,.091,.098,.105)
    ball(shirt,0,0,.528,.325,.239,.33)
    ball(cream if name!='Otis' else gold,0,-.043,.708,.29,.207,.081)
    ball(hair,0,.056,1.101,.459,.403,.45)
    ball(skin,0,-.052,1.032,.446,.4,.392)
    for sign in (-1,1):
        ball(skin,.421*sign,0,1,.078,.076,.105)
        ball(ink,.148*sign,-.429,1.028,.039,.026,.065)
        ball(cream,.148*sign-.009,-.455,1.052,.012,.009,.015)
        ball('FF999A',.229*sign,-.389,.946,.059,.019,.028)
        ball(hair,.149*sign,-.419,1.14,.067,.022,.019,sign*.12)
        ball(hair,.253*sign,-.262,1.307,.207,.134,.105,-sign*.39)
    ball(ink,0,-.432,.91,.058,.015,.023)
    if name=='Pip':
        post(cream,0,0,1.415,.431,.17)
        for i in (-1,0,1):ball(cream,i*.252,0,1.558,.247,.382,.225)
        box(cream,0,-.226,.477,.345,.06,.31)
    elif name=='Mira':
        for i in (-1,1):
            ball(hair,i*.449,.11,1.244,.213,.2,.216)
            ball(gold,i*.401,-.108,1.23,.081,.05,.081)
        post(shirt,0,0,.425,.363,.21,.29)
    else:
        ball(ivy,0,0,1.389,.481,.439,.225)
        ball(gold,0,-.34,1.334,.431,.23,.053)
        for i in (-1,1):ball(hair,i*.071,-.458,.932,.09,.034,.041,i*.22)
    export_resident(name)
print('Palette',len(palette))
