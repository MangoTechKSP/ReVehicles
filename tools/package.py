from pathlib import Path
import re, zipfile, hashlib
from xml.etree import ElementTree
root=Path(__file__).resolve().parents[1]
cfg=root/'GameData/ReVehicles/Parts/737-9.cfg'
dll=root/'GameData/ReVehicles/Plugins/ReVehicles.dll'
airbus=cfg.with_name('A320neo.cfg')
acf=cfg.with_name('A321neo.cfg')
a318=cfg.with_name('A318-112.cfg')
neo19=cfg.with_name('A319neo.cfg')
xlr=cfg.with_name('A321XLR.cfg')
jumbo=cfg.with_name('747-400.cfg')
longJumbo=cfg.with_name('747-8I.cfg')
boeing757=cfg.with_name('757-200.cfg')
long757=cfg.with_name('757-300.cfg')
boeing767=cfg.with_name('767-300ER.cfg')
short767=cfg.with_name('767-200ER.cfg')
boeing777=cfg.with_name('777-300ER.cfg')
short777=cfg.with_name('777-200ER.cfg')
boeing789=cfg.with_name('787-9.cfg')
boeing788=cfg.with_name('787-8.cfg')
boeing78x=cfg.with_name('787-10.cfg')
a330=cfg.with_name('A330-300.cfg')
a380=cfg.with_name('A380-841.cfg')
concorde=cfg.with_name('Concorde.cfg')
a319=cfg.with_name('A319-112.cfg')
original=cfg.with_name('737-200.cfg')
six=cfg.with_name('737-600.cfg')
five=cfg.with_name('737-500.cfg')
four=cfg.with_name('737-400.cfg')
cl300=cfg.with_name('737-300.cfg')
classic=cfg.with_name('A321-231.cfg')
er=cfg.with_name('737-900ER.cfg')
seven=cfg.with_name('737-700.cfg')
ng=cfg.with_name('737-800.cfg')
ceo=cfg.with_name('A320-214.cfg')
max8=cfg.with_name('737-8.cfg')
parts=[(cfg,'RV737MAX9',180),(airbus,'RVA320NEO',176),(max8,'RV737MAX8',164),(acf,'RVA321NEO',208),(ng,'RV737800',162),(ceo,'RVA320214',152),(seven,'RV737700',130),(a319,'RVA319112',126),(er,'RV737900ER',206),(classic,'RVA321231',187),(cl300,'RV737300',130),(four,'RV737400',148),(five,'RV737500',110),(six,'RV737600',110),(original,'RV737200',104),(a318,'RVA318112',109),(neo19,'RVA319NEO',158),(xlr,'RVA321XLR',184),(jumbo,'RV747400',301),(longJumbo,'RV7478I',366),(boeing757,'RV757200',195),(long757,'RV757300',236),(boeing767,'RV767300ER',218),(short767,'RV767200ER',176),(boeing777,'RV777300ER',214),(short777,'RV777200ER',278),(boeing789,'RV7879',259),(boeing788,'RV7878',245),(boeing78x,'RV78710',320),(a330,'RVA330300',284),(concorde,'RVConcorde',103),(a380,'RVA380841',471)]
expected={part for part,_,_ in parts}
if set(cfg.parent.rglob('*.cfg'))!=expected:
    raise ValueError("Part catalogue and install manifest differ")
for part,identifier,capacity in parts:
    text=part.read_text()
    assert len(re.findall(r'^\s*PART\s*$',text,re.M))==1
    assert len(re.findall(r'^\s*MODULE\s*$',text,re.M))==1
    assert 'title = #LOC_ReVehicles_'+identifier+'_title' in text and 'description = #LOC_ReVehicles_'+identifier+'_desc' in text
    assert 'name = RVJet' in text and text.count('{')==text.count('}')
    assert 'name = '+identifier in text and 'CrewCapacity = '+str(capacity) in text
    assert ('airbus = true' in text)==(part in (airbus,acf))
    assert ('variant = A320Ceo' in text)==(part==ceo)
    assert ('acf = true' in text)==(part==acf)
    assert ('variant = A318' in text)==(part==a318)
    assert any(line.strip()=='variant = A319' for line in text.splitlines())==(part==a319)
    assert ('variant = A319Neo' in text)==(part==neo19)
    assert ('variant = B744' in text)==(part==jumbo)
    assert ('variant = B748' in text)==(part==longJumbo)
    assert ('variant = B752' in text)==(part==boeing757)
    assert ('variant = B753' in text)==(part==long757)
    assert ('variant = B763' in text)==(part==boeing767)
    assert ('variant = B762' in text)==(part==short767)
    assert ('variant = B77W' in text)==(part==boeing777)
    assert ('variant = B772' in text)==(part==short777)
    assert ('variant = B789' in text)==(part==boeing789)
    assert ('variant = B788' in text)==(part==boeing788)
    assert ('variant = B78X' in text)==(part==boeing78x)
    assert ('variant = A333' in text)==(part==a330)
    assert ('variant = Concorde' in text)==(part==concorde)
    assert ('variant = A388' in text)==(part==a380)
    assert ('variant = A321Xlr' in text)==(part==xlr)
    assert ('variant = A321Ceo' in text)==(part==classic)
    assert ('variant = B732' in text)==(part==original)
    assert ('variant = B736' in text)==(part==six)
    assert ('variant = B735' in text)==(part==five)
    assert ('variant = B734' in text)==(part==four)
    assert ('variant = B733' in text)==(part==cl300)
    assert ('variant = B739' in text)==(part==er)
    assert ('variant = B737' in text)==(part==seven)
    assert ('variant = B738' in text)==(part==ng)
    assert ('max8 = true' in text)==(part==max8)
assert dll.read_bytes()[:2]==b'MZ' and dll.stat().st_size>20000
assert dll.stat().st_mtime>=max(f.stat().st_mtime for f in (root/'src').glob('*.cs')), 'Rebuild after editing the source'
assert (root/'LICENSE').stat().st_size==34020
for doc in ('README.md','CONTRIBUTING.md'):
    assert '\u672c\u9879\u76ee\u7981\u6b62 Claude \u6a21\u578b\u7f16\u8f91\u3001\u4fee\u6539\u4ee3\u7801\u6216\u63d0\u4ea4 PR\u3002' in (root/doc).read_text(encoding='utf8')
version=ElementTree.parse(root/'ReVehicles.csproj').findtext('PropertyGroup/Version')
if not version or not re.fullmatch(r'\d+\.\d+\.\d+(?:-[A-Za-z0-9]+(?:\.[A-Za-z0-9]+)*)?',version):
    raise ValueError("Expected a release version in ReVehicles.csproj")
out=root/('ReVehicles-'+version+'.zip')
# The only install root is GameData/ReVehicles. The license travels with the
# plugin, while development docs and the changelog stay on the release page.
files={f.relative_to(root).as_posix():f for f in [part for part,_,_ in parts]+[dll]}
files['GameData/ReVehicles/LICENSE']=root/'LICENSE'
locales=cfg.parent.parent/'Localization'/'Catalogue.cfg'
files[locales.relative_to(root).as_posix()]=locales
labels=locales.read_text(encoding='utf-8')
for lang in ('en-us','zh-cn'):
    section=re.search(r'(?s)'+lang+r'\s*\{([^{}]*)\}',labels)[1]
    keys=re.findall(r'(?m)^\s*(#LOC_ReVehicles_\w+) = [^\r\n]+$',section)
    required={f'#LOC_ReVehicles_{name}_{field}' for _,name,_ in parts for field in ('title','desc')}
    assert len(keys)==len(required) and set(keys)==required,lang
models=cfg.parent.parent/'Models'
catalogue={models/'RVPalette.png'}
for part,_,_ in parts:
    config=part.read_text()
    name=re.findall(r'^\s*model = ReVehicles/Models/(\w+)\s*$',config,re.M)
    assert len(name)==1 and 'attachRules = 1,1,1,1,1,1,1,1' in config,part
    assert all(config.count(node+' = ')==1 for node in ('node_stack_cargoFwd','node_stack_cargoAft','node_attach')),part
    catalogue.add(models/(name[0]+'.mu'))
assert len(catalogue)==len(parts)+1 and set(models.iterdir())==catalogue
files.update({p.relative_to(root).as_posix():p for p in catalogue})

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

def write_archive(destination, payload):
    # Ignore local timestamps, permissions and directory enumeration order.
    # Repacking the same release files should preserve its public checksum.
    with zipfile.ZipFile(destination,'w') as archive:
        for name,source in sorted(payload.items()):
            info=zipfile.ZipInfo(name, date_time=(1980,1,1,0,0,0))
            info.create_system=3
            info.external_attr=0o100644 << 16
            archive.writestr(info,source.read_bytes(),compress_type=zipfile.ZIP_DEFLATED,compresslevel=9)

temp=out.with_suffix('.zip.partial')
try:
    write_archive(temp,files)
    validate_archive(temp)
    temp.replace(out)
finally:
    if temp.exists():
        temp.unlink()
print(out.name,list(files))
print(hashlib.sha256(out.read_bytes()).hexdigest(),out.stat().st_size)
