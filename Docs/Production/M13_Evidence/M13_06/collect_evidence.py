import json
import re
import shutil
import sys
from pathlib import Path
from PIL import Image, ImageStat

ROOT = Path.cwd()
WORK = ROOT / 'Temp/M1306Verification'
EVIDENCE = ROOT / 'Docs/Production/M13_Evidence/M13_06'
REFERENCES = ROOT / 'Docs/DesignReferences/M13_06_Backlog_Concept'
REVISION = sys.argv[1]
for sub in ('actual', 'geometry', 'comparison', 'crops'):
    (EVIDENCE / sub).mkdir(exist_ok=True, parents=True)

expected = [f'{state}_{height}' for state in ('Latest', 'Top', 'Short', 'Empty', 'Long', 'Tall_Top', 'Tall_Bottom')
            for height in (720, 900, 1080)]
expected += [f'{state}_{height}' for state in ('Dark', 'Focus', 'Hover', 'Rail_Drag') for height in (720, 900)]
expected += ['Intermediate_900', 'Gameplay_Closed_900', 'Gameplay_Reopened_900']
matrix = WORK / 'matrix_final_clean'
if not (matrix / 'run.txt').read_text().endswith('DONE\n'):
    raise SystemExit('Editor capture run did not finish.')

def save_pair(left, right, destination, box=None):
    with Image.open(left) as ref, Image.open(right) as actual:
        assert ref.size == actual.size, (left, right)
        if box:
            ref, actual = ref.crop(box), actual.crop(box)
        out = Image.new('RGB', (2 * ref.width, ref.height))
        out.paste(ref, (0, 0))
        out.paste(actual, (ref.width, 0))
        out.save(destination, optimize=True)

def fit(points, box, tolerance=2):
    x0, y0, x1, y1 = points
    x, y, w, h = box
    return (x0 >= x-tolerance and y0 >= y-tolerance and x1 <= x+w+tolerance and y1 <= y+h+tolerance)

def points(box):
    x,y,w,h = box
    return x,y,x+w,y+h

def ensure_image(path, size):
    with Image.open(path) as image:
        assert image.size == size, (path, image.size)
        assert max(ImageStat.Stat(image.convert('RGB')).stddev) > 8, path

def sha(path):
    import hashlib
    return hashlib.sha256(path.read_bytes()).hexdigest()

browser_refs = {
    'Top_720':'latest_top_720', 'Top_1080':'latest_top_1080', 'Intermediate_900':'latest_middle_900',
    'Short_720':'short_latest_720', 'Short_1080':'short_latest_1080', 'Empty_1080':'empty_latest_1080',
    'Long_1080':'long_latest_1080', 'Dark_720':'dark_latest_720',
}
cases, failures = [], []
for stem in expected:
    meta = json.loads((matrix/f'{stem}.json').read_text(encoding='utf-8-sig'))
    height = int(stem.rsplit('_',1)[1])
    size = (height*16//9, height)
    assert tuple(meta['size']) == size and meta['scene'].endswith('/VN_Main.unity')
    actual = matrix / f'{stem}.png'
    ensure_image(actual, size)
    target = EVIDENCE/'actual'/actual.name
    shutil.copy2(actual, target)
    official = REFERENCES/f'M13_06_Backlog_{stem}.png'
    if official.exists():
        ref = official
    elif stem in browser_refs:
        ref = WORK/'browser'/f'{browser_refs[stem]}.png'
    else:
        ref = None
    meta['implementationCommit'] = REVISION
    meta['actualSha256'] = sha(actual)
    meta['fixture'] = not stem.startswith('Gameplay')
    meta['reference'] = ref.name if ref else None
    if ref:
        save_pair(ref,actual,EVIDENCE/'comparison'/f'{stem}.png')
    geometry = {item['path']: item for item in meta['geometry']}
    panel = geometry['Panel']['bounds']
    viewport_path = 'Panel/Reader/ScrollView/Viewport'
    viewport = geometry[viewport_path]['bounds']
    rail_path = 'Panel/Reader/ScrollView/Rail'
    rail = geometry[rail_path]
    if any(abs(a-b)>4 for a,b in zip(panel,(78,38,1444,823))):
        failures.append((stem,'shell',panel))
    if any(abs(a-b)>4 for a,b in zip(viewport,(136,252,1286,496))):
        failures.append((stem,'viewport',viewport))
    if abs(viewport[2]-1286)>1:
        failures.append((stem,'rail clearance changed viewport width',viewport))
    rows = {path:item['bounds'] for path,item in geometry.items() if re.search(r'/BacklogItem\(Clone\)#\d+$',path)}
    labels = 0
    if meta['open']:
        if len(rows) != meta['Count']:
            failures.append((stem,'row count',len(rows),meta['Count']))
        if stem.startswith(('Empty_', 'Short_')) and rail['active']:
            failures.append((stem,'rail present when no overflow'))
        for path, row in rows.items():
            if abs(row[0]-viewport[0]) > 1 or row[0]+row[2] > viewport[0]+viewport[2]-8:
                failures.append((stem,'row outside viewport horizontally',path,row))
            for suffix in ('/DialogueText','/SpeakerContainer/SpeakerNameText', '/LatestTag/Label'):
                label = geometry.get(path+suffix)
                if label and label['text']:
                    labels += 1
                    rendered = label['text']['bounds']
                    if not fit(rendered,row) or not fit(rendered,label['bounds']):
                        failures.append((stem,'rendered text outside row or its text rect',path+suffix,rendered,label['bounds']))
        tag_paths = [p for p in geometry if re.search(r'/BacklogItem\(Clone\)#\d+/LatestTag$',p)]
        if len(tag_paths) != (1 if rows else 0):
            failures.append((stem,'latest marker multiplicity',len(tag_paths)))
        if (meta['scroll'] < .002 and rows and rail['active']):
            rect = list(rows.values())[-1]
            if abs(rect[1]+rect[3]-viewport[1]-viewport[3])>2:
                failures.append((stem,'latest row end not at viewport end',rect))
        if rail['active']:
            thumb = geometry[rail_path+'/Thumb']['bounds']
            if not fit(points(thumb), rail['bounds']) or thumb[3]<47.5:
                failures.append((stem,'invalid thumb dimensions',thumb))
        for path,item in geometry.items():
            if path.endswith('/Focus') and item['active']:
                parent = geometry[path.rsplit('/',1)[0]]['bounds']
                if not fit(points(item['bounds']), parent, 0.2):
                    failures.append((stem,'focus outline leaks its target',path))
    (EVIDENCE/'geometry'/f'{stem}.json').write_text(json.dumps(meta,ensure_ascii=False,indent=1)+'\n',encoding='utf-8')
    cases.append({'case':stem,'reference':meta['reference'],'rows':len(rows),'glyphBoundsChecked':labels,
                  'viewport':viewport,'railVisible':rail['active'],'sha256':meta['actualSha256']})

for name in ('Legacy_Backlog_900','Gameplay_Open_900'):
    source=WORK/f'{name}.png'
    ensure_image(source,(1600,900))
    shutil.copy2(source,EVIDENCE/'actual'/source.name)

large_ref=REFERENCES/'M13_06_Backlog_Latest_900.png'
large_actual=matrix/'Latest_900.png'
for name,box in {
    'header':(100,53,1494,172), 'speaker_body':(132,267,1250,411),
    'latest_tag':(131,638,735,752), 'rail_thumb':(1424,244,1484,753),
    'last_row':(130,642,1418,750), 'footer':(100,778,1497,850),
}.items():
    save_pair(large_ref,large_actual,EVIDENCE/'crops'/f'{name}.png',box)
save_pair(REFERENCES/'M13_06_Backlog_Long_900.png',matrix/'Long_900.png',
          EVIDENCE/'crops'/'long_wrap.png',(128,244,1420,493))
save_pair(large_ref,matrix/'Focus_900.png',EVIDENCE/'crops'/'footer_focus.png',(1043,780,1497,849))

def luminance(rgb):
    linear = [(c/255/12.92 if c <= 10 else ((c/255+.055)/1.055)**2.4) for c in rgb]
    return sum(a*b for a,b in zip(linear,(.2126,.7152,.0722)))

def contrast(first, second):
    low, high = sorted((luminance(first), luminance(second)))
    return round((high+.05)/(low+.05),2)

colors={}
for state in ('Latest','Dark'):
    with Image.open(matrix/f'{state}_900.png') as opened:
        picture=opened.convert('RGB')
        reading=picture.getpixel((123,410))
        latest=picture.getpixel((1218,704))
        footer=picture.getpixel((1020,809))
        rail=picture.getpixel((1452,270))
        thumb=picture.getpixel((1452,701))
        back=picture.getpixel((1430,816))
        colors[state]={
            'actualPixelRgb': dict(reading=reading,latest=latest,footer=footer,rail=rail,thumb=thumb,back=back),
            'contrastRatios':{
                'bodyVsReading':contrast((237,234,227), reading),
                'narrationVsReading':contrast((196,207,202), reading),
                'speakerVsReading':contrast((215,184,138), reading),
                'latestBodyVsLatest':contrast((240,239,234), latest),
                'latestTagVsLatest':contrast((185,222,211), latest),
                'footerStatusVsFooter':contrast((183,194,189), footer),
                'thumbVsTrack':contrast(thumb,rail),
                'goldFocusVsFooter':contrast((215,184,138),footer),
                'returnCopyVsButton':contrast((237,234,227),back),
            },
        }
summary={'implementationCommit':REVISION,'cases':cases,'checks':{'captures':len(cases), 'rows':sum(c['rows'] for c in cases),
    'labels':sum(c['glyphBoundsChecked'] for c in cases),'failures':failures},'contrast':colors}
(EVIDENCE/'geometry_audit.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps(summary['checks'],ensure_ascii=False,indent=2))
print(json.dumps(colors,indent=2))
if failures:
    raise SystemExit(1)
