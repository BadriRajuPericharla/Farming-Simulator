import bpy as b, math as m
from mathutils import Vector
from pathlib import Path
out=Path(__file__).resolve().parents[2]/'ArtSource'/'Blender'
b.ops.wm.read_factory_settings(use_empty=True)
s=b.context.scene
s.render.engine='CYCLES'
s.cycles.samples=12
s.cycles.use_denoising=True
s.render.resolution_x=800
s.render.resolution_y=900
s.render.resolution_percentage=100
s.view_settings.view_transform='AgX'
s.view_settings.look='AgX - Medium High Contrast'
s.world=b.data.worlds.new('Daylight')
s.world.color=(.58,.66,.78)
skin='FFAB75'; hair='52251F'; dark='29171F'; pink='F47764'
gold='FFB32A'; straw='FFCD65'; red='E64C32'; teal='10767B'; sea='26989A'; boot='97472B'; cream='FFF4D6'
mats={}
def finish(o,n,c):
    o.name=n
    if c not in mats:
        mat=b.data.materials.new(c)
        mat.diffuse_color=tuple((int(c[i:i+2],16)/255)**2.2 for i in (0,2,4))+(1,)
        mats[c]=mat
    o.data.materials.append(mats[c])
    if o.type=='MESH':
        for p in o.data.polygons:p.use_smooth=True
    return o
def egg(n,c,x,y,z,a,d,h,t=0):
    b.ops.mesh.primitive_uv_sphere_add(segments=40,ring_count=24,location=(x,y,z))
    o=b.context.object
    o.scale=(a,d,h);o.rotation_euler.y=t
    return finish(o,n,c)
def profile(n,c,rows,x=0,y=0):
    vs=[];fs=[];N=64
    for j,(z,a,d) in enumerate(rows):
        for i in range(N):
            t=i*2*m.pi/N;vs.append((a*m.cos(t),d*m.sin(t),z))
            k=j*N+i;l=j*N+(i+1)%N
            if j:fs.append((k-N,l-N,l,k))
    fs.extend([tuple(reversed(range(N))),tuple(range(len(vs)-N,len(vs)))])
    mesh=b.data.meshes.new(n);mesh.from_pydata(vs,[],fs)
    o=b.data.objects.new(n,mesh);s.collection.objects.link(o);o.location=(x,y,0)
    o.modifiers.new('Soft edges','SUBSURF').render_levels=2
    return finish(o,n,c)
def line(n,c,r,pts):
    a=b.data.curves.new(n,'CURVE');a.dimensions='3D';a.bevel_depth=r;a.bevel_resolution=4;a.use_fill_caps=True
    p=a.splines.new('BEZIER');p.bezier_points.add(len(pts)-1)
    for q,v in zip(p.bezier_points,pts):
        q.co=v;q.handle_left_type=q.handle_right_type='AUTO'
    o=b.data.objects.new(n,a);s.collection.objects.link(o);finish(o,n,c)
    for v in (pts[0],pts[-1]):egg(n,c,*v,r,r,r)
egg('Shirt',gold,0,0,1.18,.49,.397,.485)
egg('Dungarees',teal,0,0,.905,.545,.462,.442)
egg('Bib',teal,0,-.289,1.17,.382,.151,.245)
egg('Pocket',sea,0,-.442,1.047,.212,.039,.147)
line('Pocket hem',sea,.022,[(-.19,-.467,1.122),(0,-.48,1.122),(.19,-.467,1.122)])
for i in range(7):
    t=i*2*m.pi/7
    egg('Daisy',cream,.058*m.sin(t),-.485,1.027+.058*m.cos(t),.023,.012,.042,t)
egg('Daisy',gold,0,-.504,1.027,.039,.018,.039)
for u in [-1,1]:
    x=u*.269
    egg('Trouser',teal,x,0,.627,.247,.282,.269)
    profile('Boot',boot,[(.05,.198,.25),(.12,.25,.298),(.31,.218,.247),(.46,.226,.246),(.48,.22,.24)],x)
    egg('Toe',boot,x,-.123,.198,.251,.349,.17)
    profile('Sole',hair,[(.02,.235,.332),(.025,.258,.361),(.117,.261,.364),(.133,.245,.359)],x,-.12)
    egg('Boot rim','BF6238',x,0,.443,.249,.271,.067)
    egg('Sleeve',gold,.51*u,0,1.259,.22,.268,.292,-u*.43)
    egg('Cuff',straw,.595*u,-.023,1.12,.199,.247,.09,-u*.43)
    egg('Arm',skin,.636*u,-.041,1.02,.151,.192,.212,-u*.37)
    egg('Hand',skin,.693*u,-.094,.884,.177,.186,.19)
    egg('Thumb',skin,.627*u,-.237,.912,.083,.08,.103)
    line('Strap',sea,.072,[(x,.32,1.18),(x,.18,1.53),(x,-.225,1.51),(x,-.358,1.307)])
    egg('Brass button',gold,x,-.428,1.306,.059,.022,.059)
egg('Hair',hair,0,.074,2.16,.833,.715,.735)
profile('Face',skin,[(1.485,.19,.22),(1.53,.48,.461),(1.69,.718,.631),(1.901,.81,.703),(2.25,.79,.69),(2.62,.67,.59),(2.8,.31,.3)],0,-.072)
for u in [-1,1]:
    egg('Ear',skin,.785*u,-.067,1.99,.157,.139,.191)
    egg('Ear inner',pink,.845*u,-.177,1.99,.071,.035,.096)
    egg('Side curl',hair,.706*u,-.341,2.291,.106,.145,.253,u*.243)
    egg('Eye',dark,.292*u,-.719,2.026,.069,.043,.105)
    egg('Catchlight','FFFFFF',.292*u-.016,-.76,2.066,.019,.011,.022)
    blush=egg('Blush',pink,.461*u,-.628,1.893,.106,.018,.051)
    blush.rotation_euler.z=u*.563
    line('Brow',hair,.023,[(u*.215,-.735,2.205),(u*.286,-.711,2.232),(u*.356,-.678,2.226)])
egg('Nose','F79660',0,-.764,1.938,.069,.047,.047)
line('Smile',dark,.016,[(-.108,-.75,1.844),(0,-.751,1.795),(.108,-.75,1.844)])
for x,y,z,a,t in [(-.528,-.486,2.452,.19,.44),(-.24,-.628,2.544,.21,.8),(.068,-.66,2.591,.187,.95),(.4,-.54,2.493,.18,-.79),(.59,-.453,2.446,.113,-.47)]:
    lock=egg('Fringe',hair,x,y,z,a,.114,.294,t)
    b.context.view_layer.update()
    for v in lock.data.vertices:
        world=lock.matrix_world @ v.co
        if world.z>2.54:
            world.z=2.54+(world.z-2.54)*.18
            v.co=lock.matrix_world.inverted() @ world
profile('Sunhat brim',straw,[(2.522,.74,.699),(2.55,1.069,.956),(2.6,1.136,1.01),(2.658,1.124,1),(2.682,.963,.87),(2.682,.66,.62)])
profile('Crown',straw,[(2.62,.801,.726),(2.812,.794,.7),(3.079,.68,.61),(3.15,.492,.445),(3.162,.25,.209)])
profile('Ribbon',red,[(2.658,.804,.73),(2.669,.82,.74),(2.81,.795,.71),(2.829,.78,.699)])
line('Stem','46753B',.025,[(0,0,3.136),(.046,0,3.337)])
egg('Leaf','76BC39',.196,0,3.411,.099,.072,.219,1.063)
egg('Leaf','A2CE42',-.093,0,3.381,.085,.061,.167,-1.145)
egg('Ribbon knot',red,.72,-.343,2.741,.105,.101,.097)
for i in [-1,1]:egg('Bow',red,.706+i*.079,-.349+i*.069,2.752+i*.067,.089,.119,.131,.73)
b.ops.mesh.primitive_plane_add(size=2000)
finish(b.context.object,'Studio','B6E1CC')
def aim(o):o.rotation_euler=(Vector((0,0,1.74))-o.location).to_track_quat('-Z','Y').to_euler()
for pos,power,size,color in [((-3,-4,6),590,4,(1,.84,.68)),((2,3,5),730,3,(1,.94,.74)),((3,-4,3),175,3,(.8,.9,1))]:
    b.ops.object.light_add(type='AREA',location=pos)
    o=b.context.object;o.data.energy=power;o.data.size=size;o.data.color=color;aim(o)
b.ops.object.camera_add(location=(3,-10,3.65))
s.camera=b.context.object;aim(s.camera);s.camera.data.type='ORTHO';s.camera.data.ortho_scale=4.21
for a in b.context.screen.areas:
    if a.type=='VIEW_3D':
        a.spaces.active.region_3d.view_perspective='CAMERA'
        a.spaces.active.overlay.show_overlays=False
        a.spaces.active.shading.color_type='MATERIAL'
s.render.filepath=str(out/'Sprout.png')
b.context.preferences.filepaths.save_version=0
b.ops.wm.save_as_mainfile(filepath=str(out/'Sprout.blend'))
b.ops.render.render(write_still=True)

