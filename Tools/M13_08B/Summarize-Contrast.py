import json, sys, hashlib
from pathlib import Path
from collections import Counter
from PIL import Image
r,d=map(Path,sys.argv[1:])
def load(f):return json.loads(f.read_text(encoding='utf-8-sig'))
def save(f,j):f.write_text(json.dumps(j,ensure_ascii=False,indent=2)+'\n',encoding='utf8')
def lum(rgb):
    x=[v/255 for v in rgb]
    y=[v/12.92 if v<=.04045 else ((v+.055)/1.055)**2.4 for v in x]
    return sum(a*b for a,b in zip(y,(.2126,.7152,.0722)))
def contrast(a,b):
    a,b=sorted((lum(a),lum(b)))
    return (b+.05)/(a+.05)
paired=load(r/'paired_text_contrast.json')
records=[]
for x in paired:
    path=x['path']
    if '/TitleLayer/M1307_' in path and path.rsplit('/',1)[-1] in ('M1307_BrandLine','M1307_BrandEnglish','M1307_Wordmark'):
        x.update(status='BRAND_MARK',reason='Decorative brand lockup preserved against approved artwork. Ratio recorded.')
    elif not x.get('actionable',True):
        x.update(status='INACTIVE',reason='Disabled control. Active reason labels are captured separately.')
    else:
        icon_glyphs = {'\xd7', '\u25c6', '\u25c7', '\u25cb', '\u25cf', '?'}
        floor = 3 if x['source'] in icon_glyphs or path.endswith('M13_TabIcon') else 4.5
        if x['ratio']>=floor:
            x.update(status='PASS_SAMPLE',criterion=floor)
        elif x['result']=='THIN_OR_TINTED_TEXT_REVIEW' and x.get('authoredColor') and x.get('inheritedAlpha',1)>=.99:
            nominal=[round(x['authoredColor'][c]*255) for c in 'rgb']
            ratio=contrast(nominal,x['backgroundRGB'])
            x.update(status='PASS_NOMINAL_THIN' if ratio>=floor else 'REVIEW',criterion=floor,nominalRatio=ratio)
        else:
            x.update(status='REVIEW',criterion=floor)
    records.append(x)
group=Counter(x['status'] for x in records)
focus=[x for x in load(r/'contrast-candidates.json') if x['measurement']['role']=='focus indicator']
scroll=load(r/'scroll_contrast.json')
slider=load(r/'slider_contrast.json')
remaining=[x for x in records if x['status']=='REVIEW']
switches=[]
for width in (1280,1600,1920):
    for scenario in ("settings-gameplay","settings-gameplay-reversed"):
        frame=r/f"{scenario}_{width}.json"
        point_data=load(frame)["elements"]
        with Image.open(frame.with_suffix(".png")) as screenshot:
            image=screenshot.convert("RGB")
        for thumb in (entry for entry in point_data if entry["path"].endswith("/M13_SwitchTrack/Thumb")):
            bounds=thumb["bounds"]
            track=next(e["bounds"] for e in point_data if e["path"]==thumb["path"].removesuffix("/Thumb"))
            x,y=round(bounds["x"]+bounds["width"]/2),round(image.height-bounds["y"]-bounds["height"]/2)
            side=.78 if x<track["x"]+.5*track["width"] else .22
            track_x=round(track["x"]+side*track["width"])
            a,b=image.getpixel((x,y)),image.getpixel((track_x,y))
            ratio=contrast(a,b)
            switches.append(dict(capture=frame.with_suffix(".png").name,path=thumb["path"],
                                 thumbRGB=a,trackRGB=b,thumbPoint=[x,y],trackPoint=[track_x,y],
                                 ratio=ratio,criterion=3,passed=ratio>=3))
save(d/'contrast_audit.json',dict(pairedLabelCounts=group,focus=focus,scroll=scroll,slider=slider,switches=switches,
    pairedRoleSummary={
        role: dict(count=len(values), minimum=min(values))
        for role, floor in (('text', 4.5), ('icon', 3))
        if (values := [x.get('nominalRatio', x['ratio']) for x in records
                       if x.get('criterion') == floor and x['status'].startswith('PASS_')])
    },
    review=remaining,
    rawTextSamples=f'evidence-local/{r.name}/paired_text_contrast.json',
    rawTextSamplesSha256=hashlib.sha256((r/'paired_text_contrast.json').read_bytes()).hexdigest(),
    method='IEC sRGB relative luminance. Use matched background pixel and worst detected source-colored interior. For thin text use sampled or nominal source against paired backdrop and visual inspection. Discrete review candidates require contextual adjudication.'))
index=load(d/'capture_index.json')
for row in index:
    row['localDirectory']=f'evidence-local/{r.name}'
    background=r/(Path(row['png']).stem+'.background.png')
    row['matchedBackground']=dict(file=background.name,sha256=hashlib.sha256(background.read_bytes()).hexdigest())
save(d/'capture_index.json',index)
print(dict(group))
for x in remaining[:55]:
 print(x['capture'],x['path'].split('/')[-2:],round(x['ratio'],2),round(x.get('nominalRatio',0),2),ascii(x['source'])[:60])
