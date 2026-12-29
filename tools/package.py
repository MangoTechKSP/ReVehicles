from pathlib import Path
import re, zipfile, hashlib
root=Path(__file__).resolve().parents[1]
cfg=root/'GameData/ReVehicles/Parts/737-9.cfg'
dll=root/'GameData/ReVehicles/Plugins/ReVehicles.dll'
airbus=cfg.with_name('A320neo.cfg')
max8=cfg.with_name('737-8.cfg')
for part,identifier,capacity in [(cfg,'RV737MAX9',180),(airbus,'RVA320NEO',176),(max8,'RV737MAX8',164)]:
    text=part.read_text()
    assert len(re.findall(r'^\s*PART\s*$',text,re.M))==1
    assert len(re.findall(r'^\s*MODULE\s*$',text,re.M))==1
    assert 'name = RVJet' in text and text.count('{')==text.count('}')
    assert 'name = '+identifier in text and 'CrewCapacity = '+str(capacity) in text
    assert ('airbus = true' in text)==(part==airbus)
    assert ('max8 = true' in text)==(part==max8)
assert dll.read_bytes()[:2]==b'MZ' and dll.stat().st_size>20000
assert dll.stat().st_mtime>=max(f.stat().st_mtime for f in (root/'src').glob('*.cs')), 'Rebuild after editing the source'
assert (root/'LICENSE').stat().st_size==34020
for doc in ('README.md','CONTRIBUTING.md'):
    assert '\u672c\u9879\u76ee\u7981\u6b62 Claude \u6a21\u578b\u7f16\u8f91\u3001\u4fee\u6539\u4ee3\u7801\u6216\u63d0\u4ea4 PR\u3002' in (root/doc).read_text(encoding='utf8')
out=root/'ReVehicles-0.0.3-alpha.1.zip'
# The only install root is GameData/ReVehicles. The license travels with the
# plugin, while development docs and the changelog stay on the release page.
files={f.relative_to(root).as_posix():f for f in (cfg,airbus,max8,dll)}
files['GameData/ReVehicles/LICENSE']=root/'LICENSE'

def validate_archive(archive):
    with zipfile.ZipFile(archive) as z:
        if z.testzip() is not None:
            raise ValueError("Archive checksum failure")
        names=z.namelist()
        if len(names)!=len(files) or set(names)!=set(files):
            raise ValueError("Unexpected or duplicate install paths: "+repr(names))
        for name,source in files.items():
            if not name.startswith("GameData/ReVehicles/") or name.lower().split("/").count("gamedata")!=1:
                raise ValueError("Invalid mod directory: "+name)
            if z.read(name)!=source.read_bytes():
                raise ValueError("Payload mismatch: "+name)
    # Exercise extraction directly into a clean KSP root on this platform.
    from tempfile import TemporaryDirectory
    with TemporaryDirectory() as tmp, zipfile.ZipFile(archive) as z:
        z.extractall(tmp)
        base=Path(tmp)
        for folder,only in ((base,'GameData'),(base/'GameData','ReVehicles')):
            if [x.name for x in folder.iterdir()]!=[only]:
                raise ValueError("Unexpected install root")
        for name,source in files.items():
            if (base/name).read_bytes()!=source.read_bytes():
                raise ValueError("Extraction mismatch: "+name)

temp=out.with_suffix('.zip.partial')
try:
    with zipfile.ZipFile(temp,'w',zipfile.ZIP_DEFLATED) as z:
        for name,f in files.items():
            z.write(f,name)
    validate_archive(temp)
    temp.replace(out)
finally:
    if temp.exists():
        temp.unlink()
print(out.name,list(files))
print(hashlib.sha256(out.read_bytes()).hexdigest(),out.stat().st_size)
