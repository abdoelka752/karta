"""Read-only alpha/component inspection; never crops, repaints or removes pixels."""
from pathlib import Path
from collections import deque
import hashlib,json
from PIL import Image

base=Path(__file__).resolve().parent
path=base/'icons-buttons-sheet.png'
im=Image.open(path);alpha=im.getchannel('A');w,h=im.size
mask=bytearray(1 if a>=128 else 0 for a in alpha.tobytes())
components=[]
for start in range(w*h):
    if not mask[start]:continue
    mask[start]=0;q=deque([start]);count=0;xmin=w;ymin=h;xmax=0;ymax=0
    while q:
        pos=q.popleft();y,x=divmod(pos,w);count+=1
        xmin=min(xmin,x);ymin=min(ymin,y);xmax=max(xmax,x);ymax=max(ymax,y)
        for nxt in ((pos-1 if x else -1),(pos+1 if x<w-1 else -1),pos-w,pos+w):
            if 0<=nxt<w*h and mask[nxt]:mask[nxt]=0;q.append(nxt)
    if count>=1000:components.append({'bbox':[xmin,ymin,xmax+1,ymax+1],'solid_pixels':count})
components.sort(key=lambda c:(round((c['bbox'][1]+c['bbox'][3])/2/190),c['bbox'][0]))
hist=alpha.histogram()
report={'file':path.name,'sha256':hashlib.sha256(path.read_bytes()).hexdigest(),'mode':im.mode,'size':[w,h],'alpha_extrema':list(alpha.getextrema()),'fully_transparent_fraction':round(hist[0]/(w*h),4),'fully_opaque_fraction':round(hist[255]/(w*h),4),'large_components_alpha128':len(components),'components':components,'status':'PASS' if im.mode=='RGBA' and hist[0]>0 and hist[255]>0 else 'FAIL','scope':'Alpha and component inspection only. No crops, no runtime import, no approval or small-size readability certification.'}
(base/'verification-result.json').write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8')
print(json.dumps({k:v for k,v in report.items() if k!='components'},indent=2))
