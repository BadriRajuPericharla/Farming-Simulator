"""Village kit, metres, Z up. Single UV colour atlas across every module."""
import bpy as b, math as m, random
import sys
from pathlib import Path
from mathutils import Vector
root=Path(__file__).resolve().parents[2]
out=root/'Assets/_Game/Art/Models/Village'
out.mkdir(parents=True,exist_ok=True)
b.ops.wm.read_factory_settings(use_empty=True)
b.context.preferences.filepaths.save_version=0
rng=random.Random(504)
palette=[]
parts=[]
residents_only='--residents' in sys.argv
farm_only='--farm' in sys.argv or residents_only
extras=False
cream='FFF1C9'; wood='AD6034'; shade='663B35'; tile='D84B35'; coral='FF7850'; aqua='409CB1'
glass='74CFE2'; gold='FFBC40'; stone='D8C6AC'; ivy='459A42'; lime='9BCD39'; fern='68B93C'; blue='4982B6'
def add(o,c,x,y,z):
    if c not in palette: palette.append(c)
    o.location=(x,y,z)
    o.data.uv_layers.clear() if hasattr(o.data.uv_layers,'clear') else None
    uv=o.data.uv_layers.active or o.data.uv_layers.new()
    i=palette.index(c)
    for v in uv.data:v.uv=((i%8+.5)/8,(i//8+.5)/8)
    for p in o.data.polygons:p.use_smooth=True
    parts.append(o)
    return o
def box(c,x,y,z,w,d,h,r=.055,t=0):
    b.ops.mesh.primitive_cube_add(size=1)
    o=b.context.object
    for v in o.data.vertices:v.co=Vector((v.co.x*w,v.co.y*d,v.co.z*h))
    if r:
        mod=o.modifiers.new('Rolled edges','BEVEL');mod.width=min(r,min(w,d,h)*.43);mod.segments=2
        b.ops.object.modifier_apply(modifier=mod.name)
    o.modifiers.new('Faces','WEIGHTED_NORMAL').keep_sharp=True
    b.ops.object.modifier_apply(modifier='Faces')
    o.rotation_euler.y=t
    return add(o,c,x,y,z)
def ball(c,x,y,z,w,d,h,t=0):
    b.ops.mesh.primitive_uv_sphere_add(segments=12,ring_count=8)
    o=b.context.object;o.scale=(w,d,h);o.rotation_euler.y=t
    return add(o,c,x,y,z)
def post(c,x,y,z,r,h,top=None):
    b.ops.mesh.primitive_cone_add(vertices=20,radius1=r,radius2=r if top is None else top,depth=h)
    o=b.context.object
    mod=o.modifiers.new('Edge','BEVEL');mod.width=min(.045,h*.25,r*.25);mod.segments=2
    b.ops.object.modifier_apply(modifier=mod.name)
    return add(o,c,x,y,z)
def save(name):
    b.ops.object.select_all(action='DESELECT')
    for o in parts:o.select_set(True)
    b.context.view_layer.objects.active=parts[0]
    if len(parts)>1:b.ops.object.join()
    o=b.context.object;o.name=name;o.data.name=name
    b.ops.object.transform_apply(location=True,rotation=True,scale=True)
    if extras:
        o.modifiers.new('Game triangles','TRIANGULATE')
        b.ops.object.modifier_apply(modifier='Game triangles')
    if (extras or not farm_only) and not residents_only:
        folder=out if not extras or name in ('Tree','AppleTree') else out.parent/'Resources'/'Homestead'
        folder.mkdir(parents=True,exist_ok=True)
        b.ops.export_scene.fbx(filepath=str(folder/(name+'.fbx')),use_selection=True,bake_anim=False,bake_space_transform=True,apply_scale_options='FBX_SCALE_ALL')
    parts.clear()
def window(x,y,z):
    box(wood,x,y,z,1.12,.18,1.26)
    box(glass,x,y-.09,z,.92,.08,1.05)
    box(cream,x,y-.14,z,.075,.08,1.1)
    box(cream,x,y-.14,z,1,.08,.075)
    box(cream,x,y-.1,z-.65,1.32,.38,.14)
    for i in (-1,1):box(wood,x+.68*i,y,z,.23,.14,1.16)
def building(name,c,roof):
    barn=name=='Barn';shop=name in ('Market','Bakery')
    box(c,0,0,1.55,5,4,3.1,.17)
    box(stone,0,0,.18,5.12,4.12,.36,.09)
    for i in (-1,1):
        box(cream,2.4*i,-1.98,1.55,.19,.17,3)
        window(i*1.58,-2,1.53)
        box(roof,1.37*i,0,3.8,3.34,4.94,.32,.13,i*.565)
        box(cream,1.37*i,-2.46,3.76,3.36,.16,.2,.065,i*.565)
        for j in range(8):
            box(roof,1.37*i,-2.09+j*.6,3.94,3.32,.15,.13,.05,i*.565)
        box(wood,i*2.51,0,1.56,.2,1.4,1.36)
        box(glass,i*2.61,0,1.56,.09,1.17,1.15)
        box(cream,i*2.66,0,1.56,.07,.08,1.16)
        box(cream,i*2.66,0,1.56,.07,1.2,.08)
    # Filled gable under the roof
    mesh=b.data.meshes.new('Gable')
    mesh.from_pydata([(x,y,z) for y in (-2,2) for x,z in ((-2.5,3),(2.5,3),(0,4.64))],[],[(0,1,2),(5,4,3),(0,3,4,1),(1,4,5,2),(2,5,3,0)])
    o=b.data.objects.new('Gable',mesh);b.context.collection.objects.link(o);add(o,c,0,0,0)
    for p in mesh.polygons:p.use_smooth=False
    box(roof,0,0,4.71,.44,5,.32,.13)
    box(wood,1.58,.7,4.23,.6,.64,1.55)
    box(cream,1.58,.7,5,.77,.8,.2)
    box(shade,0,-2.08,1.13,1.42,.22,2.26,.1)
    box(aqua if not barn else tile,0,-2.2,1.07,1.16,.11,2.1)
    box(cream,0,-2.23,.1,1.65,.65,.2)
    ball(gold,.38,-2.3,1,.089,.09,.09)
    if barn:
        for i in (-1,1):box(cream,0,-2.28,1.12,.11,.09,2.07,.03,i*.52)
    if shop:
        for j in range(11):
            col=cream if j%2 else roof
            box(col,(j-5)*.47,-2.5,2.66,.475,1.13,.16).rotation_euler.x=.32
            ball(col,(j-5)*.47,-3,2.45,.24,.106,.23)
        box(shade,0,-2.22,3.46,2.68,.3,.85,.14)
        box(wood,0,-2.39,3.46,2.49,.1,.69)
    else:
        ball(wood,0,-2,3.55,.48,.15,.48);ball(glass,0,-2.08,3.55,.37,.15,.37)
        for i in range(2):box(cream,0,-2.22,3.55,.07,.07,.75,.02,i*m.pi/2)
    save(name)
for a in [('Cottage','FFD17A',blue),('Farmhouse',cream,tile),('Barn','CB4434',shade),('Market','FFCE80',tile),('Bakery','FFB697',aqua)]:building(*a)
for j in range(3):
    box((cream,'F4B76F',cream)[j],0,0,1.45+j*2.52,3.5-j*.66,3.5-j*.66,2.85,.12)
    box(wood,0,0,2.79+j*2.52,3.78-j*.66,3.78-j*.66,.24)
window(0,-1.76,1.5);window(0,-1.44,4.2)
post(tile,0,0,8.99,1.96,2.4,.08);ball(gold,0,0,10.25,.24,.24,.24)
ball(shade,0,-1.11,6.53,.96,.19,.96);ball(cream,0,-1.2,6.53,.84,.15,.84)
for j in range(12):
    a=j*m.pi/6;ball(wood,.69*m.sin(a),-1.34,6.53+.69*m.cos(a),.053,.03,.053)
box(shade,0,-1.38,6.81,.08,.06,.62);box(shade,.18,-1.39,6.64,.09,.06,.46,.025,1.02)
save('ClockTower')
for name in ('Fence','Gate'):
    for i in (-1,1):
        box('CB8844',i*.97,0,.57,.2,.24,1.14)
        box('F7BE70',i*.97,0,1.12,.25,.28,.12)
    for z in (.36,.83):box('E5A555',0,0,z,2,.16,.17)
    if name=='Gate':box(wood,0,-.07,.6,1.83,.12,.13,.04,.28)
    save(name)
for name in ('Tree','AppleTree','Bush'):
    if name!='Bush':
        # Preserve the original atlas order for existing village meshes.
        continue
    bush=name=='Bush'
    for i in range(7):
        a=i*2.4;f=.47 if bush else 1
        ball((ivy,fern,fern,lime)[min(i//2,3)],m.sin(a)*(.92 if i<6 else 0)*f,m.cos(a)*(.87 if i<6 else 0)*f,(.42 if bush else 2.94)+i*.221*f,1.16*f,1.16*f,1.04*f)
    save(name)
for i in range(3):ball(('928887','ADA3A0','C4BCAC')[i],i*.64-.58,0,.19,.63,.67,.49+i*.13)
save('Rocks')
for z,r,h,c in [(.18,2.27,.36,stone),(.4,2.15,.28,cream),(.55,1.98,.12,'39BCED'),(1,.38,1,stone),(1.51,1.26,.22,cream),(1.66,1.14,.11,'39BCED'),(2,.25,.78,stone),(2.43,.73,.17,cream),(2.56,.66,.11,'39BCED')]:post(c,0,0,z,r,h)
for i in range(8):
    a=i*m.pi/4
    for r,z in [(1.18,1.11),(.69,2.09)]:ball('65DAFA',r*m.sin(a),r*m.cos(a),z,.068,.068,.61)
ball('65DAFA',0,0,2.81,.17,.17,.47)
save('Fountain')
for z,r,h,t,c in [(.25,.23,.5,.19,shade),(1.55,.11,2.3,.075,shade),(2.65,.31,.15,.25,shade),(3,.22,.62,.29,'FFDA77'),(3.47,.44,.34,.06,shade)]:post(c,0,0,z,r,h,t)
ball(gold,0,0,3.69,.09,.09,.1);save('Lamp')
for i in (-1,1):box(shade,i*.76,0,.28,.16,.64,.56)
for j in range(3):box(wood,0,j*.22-.22,.57,2,.2,.1)
for j in range(2):box('D18A46',0,.32,.75+j*.24,2,.12,.2)
save('Bench')
for key,c in [('Path','E2AC61'),('Road','BC9F89'),('Paving','E8CBA8')]:
    box(c,0,0,-.045,2,2,.09,.03);save(key)
for i in range(5):
    a=i*2.4;x=m.sin(a)*.32;y=m.cos(a)*.28
    post(fern,x,y,.17,.025,.34)
    for j in range(5):ball(cream if i%2 else gold,x+.077*m.sin(j*1.257),y+.077*m.cos(j*1.257),.34,.065,.065,.052)
    ball('FF912B',x,y,.38,.055,.055,.055)
save('Flowers')
for j in range(7):
    x=rng.uniform(-.28,.28)
    ball(fern if j%2 else lime,x,rng.uniform(-.12,.12),.104,.045,.057,rng.uniform(.11,.21)).rotation_euler.y=x*2.3
save('Tuft')
for x,z,r in [(-2,.1,1),(-1,.32,1.25),(0,.67,1.5),(1.5,.3,1.1),(2.4,.03,.81)]:
    ball('FFFCED',x,0,z,r,r*.78,r*.68)
save('Cloud')
ball('EFC27A',0,0,0,.76,.49,.04)
save('Dust')
extras=True
source=Path(__file__).with_name('homestead.py')
exec(compile(source.read_text(),str(source),'exec'))
assert len(palette)<=64
if residents_only: sys.exit(0)
img=b.data.images.new('VillagePalette',64,64)
pixels=[]
for y in range(64):
    for x in range(64):
        c=(palette+['FFFFFF']*64)[y//8*8+x//8]
        pixels.extend([int(c[k:k+2],16)/255 for k in (0,2,4)]+[1])
img.pixels=pixels;img.filepath_raw=str(out/'Palette.png');img.file_format='PNG';img.save();img.pack()
mat=b.data.materials.new('Village');mat.use_nodes=True
tex=mat.node_tree.nodes.new('ShaderNodeTexImage');tex.image=img
mat.node_tree.links.new(tex.outputs['Color'],mat.node_tree.nodes['Principled BSDF'].inputs['Base Color'])
for i,o in enumerate(sorted(b.context.scene.objects,key=lambda x:x.name)):
    o.location=(i%5*8,i//5*8,0);o.data.materials.append(mat)
b.ops.wm.save_as_mainfile(filepath=str(root/'ArtSource/Blender/Homestead.blend'))
