from pathlib import Path
import re, zipfile, hashlib
root=Path(__file__).resolve().parents[1]
cfg=root/'GameData/ReVehicles/Parts/737-9.cfg'
dll=root/'GameData/ReVehicles/Plugins/ReVehicles.dll'
text=cfg.read_text()
assert len(re.findall(r'^\s*PART\s*$',text,re.M))==1
assert len(re.findall(r'^\s*MODULE\s*$',text,re.M))==1
assert 'name = RVJet' in text and text.count('{')==text.count('}')
assert dll.read_bytes()[:2]==b'MZ' and dll.stat().st_size>20000
assert dll.stat().st_mtime>=max(f.stat().st_mtime for f in (root/'src').glob('*.cs')), 'Rebuild after editing the source'
assert (root/'LICENSE').stat().st_size==34020
for doc in ('README.md','CONTRIBUTING.md'):
    assert '\u672c\u9879\u76ee\u7981\u6b62 Claude \u6a21\u578b\u7f16\u8f91\u3001\u4fee\u6539\u4ee3\u7801\u6216\u63d0\u4ea4 PR\u3002' in (root/doc).read_text(encoding='utf8')
out=root/'ReVehicles-0.0.1-alpha.6.zip'
with zipfile.ZipFile(out,'w',zipfile.ZIP_DEFLATED) as z:
    for f in [cfg,dll,root/'LICENSE',root/'README.md',root/'CHANGELOG.md',root/'docs/validation.md',root/'docs/fleet.md']:
        z.write(f,f.relative_to(root))
with zipfile.ZipFile(out) as z:
    assert z.testzip() is None
    print(z.namelist())
print(hashlib.sha256(out.read_bytes()).hexdigest(),out.stat().st_size)