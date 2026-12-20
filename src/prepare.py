"""Build a Chinese-only translation index and the matching static OFL font subset."""
from pathlib import Path
import argparse, json, hashlib, re
from fontTools.ttLib import TTFont
from fontTools import subset
from fontTools.varLib.instancer import instantiateVariableFont

def dump(src, dst):
    table = json.loads(src.read_text(encoding="utf-8-sig"))
    assert table
    lines = []
    for key, value in table.items():
        assert key.strip() and value.strip()
        assert re.findall(r'\{\d[^}]*\}',key)==re.findall(r'\{\d[^}]*\}',value)
        assert '\t' not in value and '\\' not in value
        digest = hashlib.sha256(key.encode()).hexdigest()
        lines.append(digest+'\t'+value.replace('\r',r'\r').replace('\n',r'\n'))
    dst.write_text('\n'.join(sorted(lines))+'\n',encoding='utf8',newline='\n')

def font(input_file,dest):
    if hashlib.sha256(input_file.read_bytes()).hexdigest()!='a3041811a78c361b1de50f953c805e0244951c21c5bd412f7232ef0d899af0da':
        raise ValueError('NotoSansSC source version mismatch')
    chars=set('溯源之惧简体中文，。！？：；（）【】《》“”‘’、…—·→')
    # EP2 has its own font. Preserve the EP1 reserve from preview.9 so that
    # editing an EP2 line never changes an otherwise identical EP1 install.
    for row in Path('locale/ep1.tsv').read_text(encoding='utf8').splitlines():
        chars.update(row.split('\t',1)[1])
    chars.update(Path('locale/ep1-reserve.txt').read_text(encoding='utf8').strip())
    chars.update(chr(i) for i in range(32,127))
    chars.discard('\u200b')
    face=TTFont(input_file)
    missing=chars-set(map(chr,face.getBestCmap()))
    print('Not in Noto (check fallbacks):',sorted(missing))
    sub=subset.Subsetter()
    sub.populate(text=''.join(sorted(chars)))
    sub.subset(face)
    instantiateVariableFont(face,{'wght':500},inplace=True)
    for entry in face['name'].names:
        if entry.nameID in (1,2,3,4,6,16,17):
            entry.string= ('Regular' if entry.nameID in (2,17) else 'MagiusSC').encode(entry.getEncoding())
    # Fixed sfnt timestamp of the verified EP1 subset (seconds since 1904).
    face.recalcTimestamp=False
    face['head'].modified=3880582621
    face.save(dest)
    restored=TTFont(dest)
    print('Font cmap:',len(restored.getBestCmap()),'Codepoints in script:',len(chars))
    assert not [c for c in chars if ord(c)>=0x3000 and ord(c) not in restored.getBestCmap()]

if __name__=='__main__':
    p=argparse.ArgumentParser()
    p.add_argument('--ep1',type=Path)
    p.add_argument('--ep2',type=Path)
    p.add_argument('--font',type=Path)
    p.add_argument('--out',type=Path,default=Path('build/MagiusSC.ttf'))
    a=p.parse_args()
    for i,src in enumerate([a.ep1,a.ep2],1):
        if src:dump(src,Path('locale/ep%d.tsv'%i))
    if a.font:
        a.out.parent.mkdir(parents=True,exist_ok=True)
        font(a.font,a.out)
