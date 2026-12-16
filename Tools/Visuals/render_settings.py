"""Print each scene's RenderSettings and LightingData reflection/lightmap links, with asset paths resolved."""
import re, sys, os, glob
proj = sys.argv[1]
guid_path = {}
for meta in glob.glob(os.path.join(proj, 'Assets', '**', '*.meta'), recursive=True):
    m = re.search(r'guid: ([0-9a-f]{32})', open(meta, encoding='utf-8', errors='ignore').read(400))
    if m: guid_path[m.group(1)] = os.path.relpath(meta[:-5], os.path.join(proj, 'Assets'))
res = lambda t: re.sub(r'\{fileID: (-?\d+), guid: ([0-9a-f]{32}), type: \d\}', lambda m: guid_path.get(m.group(2), 'builtin:' + m.group(1) if m.group(2).startswith('0000') else 'MISSING ' + m.group(2)), t)
keys = ('m_Fog:', 'm_FogMode', 'm_FogColor', 'm_FogDensity', 'm_LinearFogStart', 'm_LinearFogEnd', 'm_AmbientMode', 'm_AmbientSkyColor', 'm_AmbientIntensity', 'm_SkyboxMaterial', 'm_Sun', 'm_DefaultReflectionMode', 'm_DefaultReflectionResolution', 'm_ReflectionIntensity', 'm_CustomReflection', 'm_SubtractiveShadowColor', 'm_GIWorkflowMode', 'm_LightmapsBakeMode', 'm_LightmapsMode')
for scene in sorted(glob.glob(os.path.join(proj, 'Assets', 'Scenes', '*.unity'))):
    t = open(scene, encoding='utf-8', errors='ignore').read()
    rs = t.split('RenderSettings:')[1].split('--- !u!')[0]
    print('==', os.path.basename(scene))
    for line in rs.splitlines():
        if line.strip().startswith(keys): print('  ', res(line.strip()))
    ld = os.path.join(proj, 'Assets', 'Scenes', os.path.basename(scene)[:-6], 'LightingData.asset')
    if os.path.exists(ld):
        lt = open(ld, encoding='utf-8').read()
        cubes = re.findall(r'm_BakedReflectionProbeCubemaps:\n((?:  - .*\n)*)', lt)
        print('   LD cubemaps:', res(cubes[0]).strip().replace('\n', ' ') if cubes else None)
        print('   LD lightmaps:', len(re.findall(r'm_Lightmap: \{fileID: [1-9]', lt)), 'missing:', [g for g in re.findall(r'guid: ([0-9a-f]{32})', lt) if g not in guid_path])
