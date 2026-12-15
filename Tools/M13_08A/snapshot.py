import hashlib,json,os,sys,winreg
from pathlib import Path
def sha(p):
    with p.open("rb") as f: return hashlib.file_digest(f,"sha256").hexdigest()
def fs(p):
    if not p.exists(): return None
    rows=[]
    def visit(d):
        for f in sorted(d.iterdir()):
            if f.lstat().st_file_attributes & 1024: raise RuntimeError("Reparse point in snapshot")
            if f.is_dir(): visit(f)
            else: rows.append([f.relative_to(p).as_posix(),f.stat().st_size,sha(f)])
    visit(p)
    return rows
def reg(path):
    try: key=winreg.OpenKey(winreg.HKEY_CURRENT_USER,path)
    except FileNotFoundError: return None
    with key:
        children,values,_=winreg.QueryInfoKey(key)
        digests=[]
        for i in range(values):
            n,v,t=winreg.EnumValue(key,i)
            digests.append(hashlib.sha256(json.dumps([n,v.hex() if isinstance(v,bytes) else v,t]).encode()).hexdigest())
        return [sorted(digests),{n:reg(path+"\\"+n) for n in sorted(winreg.EnumKey(key,i) for i in range(children))}]
base=Path(os.environ["USERPROFILE"])/"AppData"/"LocalLow"/"DefaultCompany"/"My project"
snapshot={"production":fs(base),"editorPrefs":reg(r"Software\Unity\UnityEditor\DefaultCompany\My project"),"playerPrefs":reg(r"Software\DefaultCompany\My project")}
Path(sys.argv[1]).write_text(json.dumps(snapshot,sort_keys=True,indent=2),encoding="utf-8")
