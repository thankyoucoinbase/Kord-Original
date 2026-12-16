"""Per-scene inventory: lightmapped renderers, static-batch info, combined meshes, probes."""
import re, sys, os, glob, collections

proj = sys.argv[1]
guid_path = {}
for meta in glob.glob(os.path.join(proj, 'Assets', '**', '*.meta'), recursive=True):
    with open(meta, encoding='utf-8', errors='ignore') as f:
        m = re.search(r'guid: ([0-9a-f]{32})', f.read(400))
    if m: guid_path[m.group(1)] = os.path.relpath(meta[:-5], proj)

def docs(path):
    txt = open(path, encoding='utf-8', errors='ignore').read()
    parts = re.split(r'^--- !u!(\d+) &(-?\d+)[^\n]*\n', txt, flags=re.M)
    out = {}
    for i in range(1, len(parts) - 2, 3):
        out[parts[i+1]] = (int(parts[i]), parts[i+2])
    return out

for scene in sorted(glob.glob(os.path.join(proj, 'Assets', 'Scenes', '*.unity'))):
    name = os.path.basename(scene)[:-6]
    d = docs(scene)
    go_of = {}; mf_mesh = {}; rend = {}
    for fid, (cls, body) in d.items():
        g = re.search(r'm_GameObject: \{fileID: (-?\d+)\}', body)
        if cls == 33:
            m = re.search(r'm_Mesh: \{fileID: (-?\d+)(?:, guid: ([0-9a-f]+))?', body)
            mf_mesh[g.group(1)] = (m.group(1), m.group(2)) if m else None
        if cls in (23, 137):
            sb = re.search(r'm_StaticBatchInfo:\s*\n\s*firstSubMesh: (\d+)\s*\n\s*subMeshCount: (\d+)', body)
            rend[fid] = (cls, g.group(1), int(sb.group(2)) if sb else 0, 'm_StaticBatchRoot: {fileID: 0}' not in body)
    nbatched = sum(1 for r in rend.values() if r[2] > 0 or r[3])
    meshes = collections.Counter()
    for fid, (cls, go, sbc, root) in rend.items():
        if cls == 23 and go in mf_mesh and mf_mesh[go] and mf_mesh[go][1]:
            meshes[guid_path.get(mf_mesh[go][1], mf_mesh[go][1])] += 1
    combined = {k: v for k, v in meshes.items() if 'Combined' in k}
    probes = sum(1 for c, _ in d.values() if c == 215)
    ld = os.path.join(proj, 'Assets', 'Scenes', name, 'LightingData.asset')
    ids, uv = [], collections.Counter()
    if os.path.exists(ld):
        t = open(ld, encoding='utf-8').read()
        ids = re.findall(r'targetObject: (-?\d+)', t.split('m_LightmappedRendererDataIDs:')[1].split('m_EnlightenSceneMapping')[0])
        for g in re.findall(r'uvMesh: \{fileID: \d+, guid: ([0-9a-f]+)', t): uv[guid_path.get(g, g)] += 1
    missing = [i for i in ids if i not in rend]
    print(f'== {name}: renderers {len(rend)}, static-batched {nbatched}, reflection probes {probes}')
    print(f'   lightmapped ids {len(ids)} (not a renderer in scene: {len(missing)}), uvMesh refs {dict(uv)}')
    print(f'   combined meshes on renderers: {combined}')
