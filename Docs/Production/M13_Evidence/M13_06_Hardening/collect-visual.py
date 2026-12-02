from pathlib import Path
from PIL import Image, ImageChops
import json
import shutil

root = Path.cwd()
work = root / 'Temp/M1306Hardening/hardening-captures'
docs = root / 'Docs/Production/M13_Evidence'
dest = docs / 'M13_06_Hardening'
prior = docs / 'M13_06/actual'
for folder in ('actual', 'comparison', 'geometry'):
    (dest / folder).mkdir(parents=True, exist_ok=True)

stems = [f'{case}_{height}' for case in ('Latest','Long','Tall_Top','Tall_Bottom','Empty','Short')
         for height in (720,900,1080)]
stems += ['Intermediate_900','Rail_Drag_900','Focus_900','Gameplay_Closed_900','Gameplay_Reopened_900']
checks = []

def contains(inner, outer, tolerance=2):
    x,y,w,h = outer
    return inner[0] >= x-tolerance and inner[1] >= y-tolerance and inner[2] <= x+w+tolerance and inner[3] <= y+h+tolerance

for stem in stems:
    data = json.loads((work / f'{stem}.json').read_text(encoding='utf-8-sig'))
    resolution = tuple(data['size'])
    names = {v['path']:v for v in data['geometry']}
    viewport = names['Panel/Reader/ScrollView/Viewport']['bounds']
    assert all(abs(a-b) <= 2 for a,b in zip(viewport,(136,252,1286,496))), (stem,viewport)
    shell = names['Panel']['bounds']
    assert all(abs(a-b) <= 2 for a,b in zip(shell,(78,38,1444,823))), (stem,shell)
    baseline_names = {item['path']:item for item in json.loads(
        (prior.parent/'geometry'/f'{stem}.json').read_text(encoding='utf-8-sig'))['geometry']}
    landmarks = (
        'Panel/ReaderHeader','Panel/Reader','Panel/ReaderFooter',
        'Panel/Reader/ScrollView/Rail','Panel/Reader/ScrollView/Rail/Track','Panel/Reader/ScrollView/Rail/Thumb',
    )
    geometry_deltas = {}
    for key in landmarks:
        if key in baseline_names and key in names:
            delta = max(abs(a-b) for a,b in zip(baseline_names[key]['bounds'],names[key]['bounds']))
            assert delta <= 2, (stem,key,delta)
            geometry_deltas[key] = delta
    if stem.startswith(('Latest_','Long_','Tall_Bottom_','Short_')):
        assert sum(path.endswith('/LatestTag') and item['active'] for path,item in names.items()) == 1, stem
    if stem.startswith(('Empty_','Short_')):
        assert not names['Panel/Reader/ScrollView/Rail']['active'], stem
    glyph_count=0
    for path, obj in names.items():
        if '/BacklogItem(Clone)#' not in path or not obj.get('text'):
            continue
        row = path[:path.index('/',path.index('/BacklogItem(Clone)#')+1)]
        assert contains(obj['text']['bounds'],names[row]['bounds']), (stem,path)
        assert contains(obj['text']['bounds'],obj['bounds']), (stem,path)
        glyph_count+=len(obj['text'].get('codepoints',[])) or 1

    before=Image.open(prior/f'{stem}.png').convert('RGB')
    after=Image.open(work/f'{stem}.png').convert('RGB')
    assert before.size == after.size == resolution
    frame_cols = (round(resolution[0]*.085), round(resolution[0]*.888))
    frame_rows = (round(resolution[1]*.28), round(resolution[1]*.831))
    box = (frame_cols[0],frame_rows[0],frame_cols[1],frame_rows[1])
    differences = ImageChops.difference(before.crop(box),after.crop(box)).convert('L').histogram()
    pixels = sum(differences)
    pair=Image.new('RGB',(resolution[0]*2,resolution[1]))
    pair.paste(before,(0,0))
    pair.paste(after,(resolution[0],0))
    pair.save(dest/'comparison'/f'{stem}.jpg',quality=90)
    shutil.copy2(work/f'{stem}.png',dest/'actual'/f'{stem}.png')
    geometry = data.pop('geometry')
    metadata = json.dumps(data, ensure_ascii=False, indent=2)
    rows = ',\n'.join('    ' + json.dumps(row, ensure_ascii=False) for row in geometry)
    (dest/'geometry'/f'{stem}.json').write_text(metadata.rstrip()[:-1].rstrip() +
        ',\n  "geometry": [\n' + rows + '\n  ]\n}\n', encoding='utf-8')
    checks.append(dict(case=stem,size=resolution,viewport=viewport,shell=shell,glyphBoundsChecked=glyph_count,
                       landmarkMaximumDeltas=geometry_deltas, viewportPixelsChangedOver7=round(100*sum(differences[8:])/pixels,4)))

(dest/'visual-checks.json').write_text(json.dumps(checks,indent=2)+'\n',encoding='utf-8')
print(len(checks),'comparisons')
for row in checks: print(row['case'],row['viewportPixelsChangedOver7'])
