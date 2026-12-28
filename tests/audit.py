"""Confere recursos e assinaturas públicas do Bunny Loader sem carregar o jogo."""
from pathlib import Path
import argparse
import json
import re
import struct
import zipfile

root = Path(__file__).resolve().parents[1]
mod = root / 'mod'
parser = argparse.ArgumentParser()
parser.add_argument('--loader', type=Path, help='Checkout do repositório oficial Bunny-Loader')
parser.add_argument('--original', type=Path, help='Pacote 0.2.0 original')
parser.add_argument('--split', type=Path, help='Pacote oficial usado na verificação de colisões de nomes')
args = parser.parse_args()
manifest = json.loads((mod/'manifest.json').read_text())
assert manifest["uid"] == "82f0e5a2-115b-493e-b787-2071c9140dcb"
assert manifest["id"] == "ArcaneAscension" and manifest["blVersion"] == 3
cs = {p.name: p.read_text() for p in mod.glob('*.cs')}
weapons = re.findall(r'ItemID\.(\w+)', cs['Schools.cs'].split('internal static bool Find')[0])
assert len(set(weapons)) == len(weapons) == 75
if args.original:
    with zipfile.ZipFile(args.original) as original:
        names = original.namelist()
        legacy = original.read('ArcaneAscension.cs').decode().split('static Grimoire()')[1].split('internal static bool Find')[0]
        old = set(re.findall(r'ItemID\.(\w+)', legacy))
        assert len(old) == 57 and old <= set(weapons)
        for p in names:
            if p.endswith('.png'):
                assert original.read(p) == (mod/p).read_bytes()
        print('OK 57 IDs originais e', sum(n.endswith('.png') for n in names), 'PNGs originais intactos')
for path in sorted((mod/'Localization').glob('*.hjson')):
    lang = json.loads(path.read_text())
    assert len(lang['Items']) == 14 and len(lang['Projectiles']) == 8
    for section in ['Items', 'Projectiles']:
        for item in lang[section]:
            assert ('class ' + item + ' :') in ''.join(cs.values())
            assert (mod/(item + '.png')).exists()
for i in range(6):
    for key, size in [('Art/Seal', (80, 80)), ('Art/Wake', (16, 10)), ('Rune', (16, 16))]:
        data = (mod/(key + str(i) + '.png')).read_bytes()
        assert struct.unpack('>II', data[16:24]) == size
    for tag in ['Cast', 'Hit']:
        assert (mod/'Sounds'/(tag + str(i) + '.ogg')).read_bytes().startswith(b'OggS')
assert (mod/'Art/Glow.png').exists() and (mod/'Halo.png').exists()
for name,w,h in [('Bud',56,40),('Vine',176,52),('Lune',64,64),('Tide',64,104),
                 ('Ray',256,36),('Ember',64,46),('Nova',112,112),('Well',112,112),('Prism',84,46)]:
    data = (mod/'Art'/(name+'.png')).read_bytes()
    assert struct.unpack('>II',data[16:24]) == (w,8*h), name
assert not list(mod.rglob('*.dll'))
print('OK manifesto, arte, áudio e localização de itens')
if args.split:
    with zipfile.ZipFile(args.split) as split:
        sm = json.loads(split.read('manifest.json'))
        assert sm['id'] == 'Split' and sm['uid'] != manifest['uid'] and sm['blVersion'] == 3
        assert sm['id'] != manifest['id'] and sm['id'] not in manifest.get('dependencies', [])
        print('OK Split', sm['version'], 'identidades distintas, sem dependência obrigatória')
if args.loader:
    graphics = args.loader/'csharp/BunnyLoader/Microsoft/Xna/Framework/Graphics'
    assert 'namespace Microsoft.Xna.Framework.Graphics;' in (graphics/'Color.cs').read_text()
    assert 'struct Texture2D' in (graphics/'Texture2D.cs').read_text()
    for name, text in cs.items():
        if re.search(r'\b(Color|Texture2D|SpriteEffects)\b', text):
            assert 'using Microsoft.Xna.Framework.Graphics;' in text, name
    t = args.loader/'csharp/BunnyLoader/Terraria'
    ml = t/'ModLoader'
    def types(args):
        return ','.join(' '.join(a.strip().split()[:-1]) for a in args.split(','))
    def signatures(text, qualifier):
        for result, name, arg in re.findall(r'(?:public|protected) (?:' + qualifier + r') ([\w?]+) (\w+)\(([^)]*)\)', text):
            yield result, name, types(arg)
    count = 0
    for script in cs.values():
        for cls, parent, body in re.findall(r'public (?:sealed|abstract) class (\w+) : (\w+)\s*\{(.*?)(?=\npublic (?:sealed|abstract) class|\Z)', script, re.S):
            if parent in ('Wand', 'Loom', 'Sigil'):
                parent = 'ModItem' if parent in ('Wand', 'Loom') else 'ModProjectile'
            if parent == 'ModConfig':
                assert 'abstract ConfigScope Mode' in (ml/'Config/ModConfig.cs').read_text()
                continue
            base = (ml/(parent+'.cs')).read_text() + (ml/'ModType.cs').read_text()
            if parent == 'GlobalProjectile':
                base += (ml/'GlobalTypeOfEntity.cs').read_text().replace('TEntity', 'Projectile')
                assert 'virtual bool InstancePerEntity' in (ml/'GlobalType.cs').read_text()
            hooks = set(signatures(base, 'virtual|abstract'))
            for sig in signatures(body, 'override'):
                assert sig in hooks, (cls, parent, sig)
                count += 1
    assert count >= 70
    cond = (t/'Condition.cs').read_text()
    for c in set(re.findall(r'Condition\.(\w+)', cs['Workshop.cs'])):
        assert 'Condition '+c+' =' in cond
    print('OK', count, 'assinaturas de métodos e condições de progressão conferidas no código oficial')

# Compare the actual imports with the source. A stale delivery must not pass.
name = manifest['id'] + '-' + manifest['version']
packages = [root/'entregas'/(name + ext) for ext in ('.bl', '.zip')]
assert packages[0].read_bytes() == packages[1].read_bytes()
with zipfile.ZipFile(packages[0]) as release:
    assert release.testzip() is None
    expected = {p.relative_to(mod).as_posix() for p in mod.rglob('*') if p.is_file()}
    assert 'manifest.json' in expected and sorted(release.namelist()) == sorted(expected)
    for path in expected:
        assert release.read(path) == (mod/path).read_bytes(), path
    print('OK pacotes .bl e .zip idênticos,', len(expected), 'arquivos iguais aos de mod/')
