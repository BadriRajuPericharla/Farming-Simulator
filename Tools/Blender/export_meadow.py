"""Run Bob eval ArtSource/Bob/Meadow.pipe --scene --out Logs/Meadow.glb first."""
import bpy as b
from pathlib import Path
from mathutils import Vector
root=Path(__file__).resolve().parents[2]
dest=root/'Assets/_Game/Art/Models/Resources'
b.ops.wm.open_mainfile(filepath=str(root/'ArtSource/Blender/Sprout.blend'))
s=b.context.scene
groups={}
def group(key,o):
    groups.setdefault(key,[]).append(o)
for o in list(s.objects):
    n=o.name.split('.')[0]
    if n=='Studio' or o.type not in ('MESH','CURVE'):
        b.data.objects.remove(o,do_unlink=True)
        continue
    key='Body'
    if n in ('Trouser','Toe','Boot','Sole','Boot rim'): key='Leg'
    if n in ('Sleeve','Cuff','Arm','Hand','Thumb'): key='Arm'
    if key!='Body': key+=('A' if o.location.x<0 else 'B')
    group(key,o)
    if o.type=='CURVE':
        o.data.resolution_u=5
        o.data.bevel_resolution=1
    else:
        o.modifiers.clear()
        mod=o.modifiers.new('Reduce','DECIMATE')
        mod.ratio=.14 if len(o.data.vertices)>600 else .34
b.ops.import_scene.gltf(filepath=str(root/'Logs/Meadow.glb'))
for o in list(b.context.selected_objects):
    if o.type!='MESH': continue
    n=o.name.split('.')[0]
    print('Bob',n)
    mat=o.active_material
    if mat:
        color=mat.node_tree.nodes.get('Principled BSDF').inputs['Base Color'].default_value
        mat.name=''.join('%02X'%round(v**(1/2.2)*255) for v in color[:3])
    group('Tree' if n in ('trunk','crown','buds','fruit') else 'Fence' if n in ('posts','rails') else 'House',o)
assert len(groups)==8
b.ops.object.select_all(action='DESELECT')
for key,items in groups.items():
    for o in items:o.select_set(True)
    b.context.view_layer.objects.active=items[0]
    b.ops.object.convert(target='MESH')
    b.ops.object.join()
    o=b.context.object
    o.name=key
    b.ops.object.transform_apply(location=True,rotation=True,scale=True)
    offset=Vector((4 if key=='Tree' else -4 if key=='Fence' else 0,0,0))
    for v in o.data.vertices:v.co-=offset
    print(key,len(o.data.vertices),list(o.dimensions))
    b.ops.object.select_all(action='DESELECT')
for key,items in groups.items():b.data.objects[key].select_set(True)
b.ops.export_scene.fbx(filepath=str(dest/'MeadowKit.fbx'),use_selection=True,bake_anim=False,bake_space_transform=True,apply_scale_options='FBX_SCALE_ALL',use_mesh_modifiers=True)
