// Original sprites and masks. Run from the repository root with Node 22+.
import {deflateSync, crc32} from "node:zlib";
import {writeFileSync} from "node:fs";
const b32=n=>{const b=Buffer.alloc(4); b.writeUInt32BE(n); return b};
const chunk=(key,data)=>{const b=Buffer.concat([Buffer.from(key),data]);return Buffer.concat([b32(data.length),b,b32(crc32(b))])};
const tau=Math.PI*2;
export function sprite(name,w,h,paint) {
  const stride=w*4+1, pixels=Buffer.alloc(stride*h);
  function dot(x,y,c=0xffffffff){
    x=Math.round(x);y=Math.round(y);
    if(x>=0&&x<w&&y>=0&&y<h)pixels.writeUInt32BE(c>>>0,stride*y+4*x+1);
  }
  function line(a,b,c){
    const d=Math.max(1,Math.ceil(Math.max(Math.abs(b[0]-a[0]),Math.abs(b[1]-a[1]))));
    for(let j=0;j<=d;j++)dot(a[0]+(b[0]-a[0])*j/d,a[1]+(b[1]-a[1])*j/d,c);
  }
  function path(points,c){for(let i=1;i<points.length;i++)line(points[i-1],points[i],c)}
  function arc(x,y,r,a=0,b=tau,c){
    const n=Math.ceil((b-a)*r*2);
    for(let i=0;i<=n;i++){const t=a+(b-a)*i/n;dot(x+r*Math.cos(t),y+r*Math.sin(t),c)}
  }
  function gem(x,y,rx,ry,palette){
    for(let i=-ry;i<=ry;i++)for(let j=-rx;j<=rx;j++){
      const t=Math.abs(i)/ry+Math.abs(j)/rx;
      if(t<=1.001)dot(x+j,y+i,palette[t>.8?0:t>.55?1:i+j>0?2:3]);
    }
    dot(x,y-1,0xffffffff);
  }
  paint({dot,line,path,arc,gem});
  const header=Buffer.concat([b32(w),b32(h),Buffer.from([8,6,0,0,0])]);
  const png=Buffer.concat([Buffer.from('89504e470d0a1a0a','hex'),chunk('IHDR',header),chunk('IDAT',deflateSync(pixels,{level:9})),chunk('IEND',Buffer.alloc(0))]);
  writeFileSync('mod/'+name+'.png',png);
}
const white=0xffffffff, soft=0xffffff9b, thin=0xffffff59;
for(let k=0;k<6;k++) {
  const n=[3,5,4,6,3,4][k];
  sprite('Art/Seal'+k,80,80,({dot,arc,path,line})=>{
    const p=(a,r)=>[39.5+Math.cos(a)*r,39.5+Math.sin(a)*r];
    arc(39.5,39.5,28,0,tau,soft);
    arc(39.5,39.5,20,0,tau,thin);
    for(let j=0;j<n;j++){
      const a=tau*j/n-Math.PI/2, b=a+tau/n;
      const points=(list,col)=>path(list.map(([off,r])=>p(a+off,r)),col);
      arc(39.5,39.5,31,a+.16,b-.16,white);
      arc(39.5,39.5,33,a+.23,b-.23,thin);
      for(let i=1;i<=7;i++){
        const angle=a+(b-a)*i/8;
        line(p(angle,28),p(angle,i===4?35:30),i===4?white:soft);
      }
      points([[0,37],[-.11,31],[0,24],[.11,31],[0,37]],white);
      line(p(a,29),p(a,32),white);
      if(k===0){
        for(let i=0;i<=38;i++){
          const t=i/38;
          dot(...p(a+t*tau/n,19+5*Math.sin(t*tau)),white);
        }
        arc(...p(a+.4,19),2,0,tau,white);
      } else if(k===1){
        points([[-.48,17],[0,27],[.24,14],[0,18],[-.48,17]],white);
        points([[-.14,16],[-.2,12],[0,16]],soft);
      } else if(k===2){
        for(const side of [-1,1]){
          points([[0,26],[side*.31,23],[side*.42,18],[0,12],[0,26]],white);
          points([[side*.24,20],[0,16]],soft);
        }
      } else if(k===3){
        line(p(a,25),p(a+tau/3,25),white);
        line(p(a,13),p(a,26),soft);
        arc(...p(a+.52,23),2,0,tau,soft);
      } else if(k===4){
        const start=a+Math.PI*.1;
        arc(...p(a,14),11,start-1.89,start+1.89,white);
        arc(...p(a,10),10,start-1.54,start+1.54,soft);
        line(p(a,27),p(b,27),soft);
      } else {
        line(p(a,26),p(b,26),white);
        line(p(a+.785,24),p(b+.785,24),soft);
        points([[-.28,21],[0,13],[.28,21]],white);
      }
    }
  });
}
const wakes=[
 ['      ##     ','   ###  ##   ',' ##     ###  ','#    ####  ##','  ###        '],
 ['       #     ','  #   ####   ','   ####### # ','#############','    ######   ','       ##    '],
 ['     ####    ','    ##  ###  ','   ## ###  # ','###########  ','   ###       '],
 ['        #    ','       ###   ','#############','       ###   ','        #    '],
 ['      ####   ','   #####     ','  ###        ','  ###        ','   #####     ','      ####   '],
 ['      ##     ','    ### ###  ',' ###      ###','    ### ###  ','      ##     ']
];
wakes.forEach((rows,k)=>sprite('Art/Wake'+k,16,10,({dot})=>rows.forEach((s,y)=>[...s].forEach((v,x)=>{
  if(v==='#')dot(x+1,y+2,x<4?soft:white);
}))));
sprite('Art/Glow',40,40,({dot})=>{
  for(let i=0;i<40;i++)for(let j=0;j<40;j++){
    const f=Math.max(0,1-Math.hypot(i-19.5,j-19.5)/20);
    const a=9*Math.round(f*f*25);
    if(a)dot(i,j,0xffffff00+a);
  }
});
const ink=0x191431ff,bronze=0x774347ff,gold=0xe7953dff,lemon=0xffed91ff,ivory=0xfffbe0ff;
const metal=[ink,bronze,gold,lemon],jade=[ink,0x217986ff,0x24d7c9ff,0xb0fff1ff],amethyst=[ink,0x4c368aff,0x9264dbff,0xe8b7ffff];
sprite('Octave',44,44,({line,arc,gem,path,dot})=>{
  for(let j=-3;j<=3;j++)line([4+j,40],[30+j,14],[ink,bronze,gold,lemon,bronze,ink,ink][j+3]);
  for(let j=9;j<26;j+=5){
    line([j-3,42-j],[j+3,47-j],ink);
    line([j-3,41-j],[j+3,46-j],j>17?gold:jade[1]);
    dot(j-1,43-j,ivory);
  }
  gem(4,39,4,4,jade);
  for(let i=0;i<3;i++)arc(30,13,9+i,-.18,Math.PI*1.55,[bronze,lemon,ink][i]);
  for(const j of [-1,1]){
    const inv=([x,y])=>j===1?[x,y]:[43-y,43-x];
    const v=[[19,27],[15,18],[16,8],[19,4],[20,14],[25,21],[19,27]];
    for(let i=0;i<4;i++)path(v.map(([x,y])=>inv([x+i,y])),[ink,bronze,gold,lemon][i]);
    const [x,y]=inv([19,10]);gem(x,y,3,4,amethyst);
  }
  gem(22,21,5,5,metal);
  gem(30,13,6,8,jade);gem(39,4,3,4,metal);
  line([28,13],[32,13],white);line([30,10],[30,16],white);
});
sprite('OctaveStar',24,24,({line,arc,gem})=>{
  for(let i=0;i<8;i++){
    const a=tau*i/8,u=r=>[11.5+Math.cos(a)*r,11.5+Math.sin(a)*r];
    line(u(0),u(i%2?9:11),i%2?gold:jade[2]);
  }
  arc(11.5,11.5,7,0,tau,jade[2]);
  gem(12,12,6,7,amethyst);
  gem(12,12,4,5,jade);
  line([9,12],[15,12],white);
});
sprite('DewLens',28,28,({dot,gem,arc,line})=>{
  for(let i=4;i>=-3;i--)line([16+i,18],[23+i,25],[ink,bronze,gold,lemon,bronze,jade[1],ink,ink][4-i]);
  for(let r=11;r>=0;r--)arc(11,11,r,0,tau,[ink,gold,lemon,bronze,ink,jade[1],jade[2],jade[1],jade[3],jade[2],ivory,white][11-r]);
  gem(11,11,5,7,jade);dot(7,7,white);dot(7,6,white);dot(6,7,white);
  gem(21,22,3,3,amethyst);
});
sprite('Pendulum',32,32,({arc,gem,line})=>{
  for(let i=0;i<9;i++)for(const s of [-1,1])gem(16+s*(12-i),3+i,2,2,metal);
  for(let r=11;r>7;r--)arc(16,17,r,0,tau,[ink,lemon,gold,ink][11-r]);
  gem(16,17,8,10,amethyst);line([16,10],[16,20],lemon);
  gem(16,20,4,5,jade);gem(16,7,4,4,metal);gem(16,28,3,3,metal);
});

// Carved tuning forks with a floating shuttle. The later tiers gain a
// second orbit and a crown rather than being simple palette swaps.
for (const [tier, name] of ["RainLoom","DawnLoom","ZenithLoom"].entries()) {
  const stone = [jade,metal,amethyst][tier];
  sprite(name,44,44,({line,path,dot,gem,arc})=>{
    for(let j=-3;j<=3;j++)line([5+j,39],[23+j,21],[ink,bronze,lemon,gold,bronze,ink,ink][j+3]);
    for(let i=8;i<20;i+=4)gem(i,40-i,3,3,stone);
    gem(5,39,5,5,metal);gem(5,39,3,3,stone);
    if(tier>0)for(let r=10;r<=12;r++)arc(29,14,r,-.3,tau-.9,[bronze,lemon,ink][r-10]);
    for(const s of [1,-1]){
      const f=([x,y])=>s===1?[x,y]:[43-y,43-x];
      for(let j=-2;j<=2;j++)path([[21+j,23],[16+j,15],[21+j,5],[25+j,3]].map(f),[ink,bronze,gold,lemon,ink][j+2]);
      let [x,y]=f([17,13]);
      gem(x,y,4,4,stone);
      if(tier===2){
        for(let j=0;j<3;j++)path([[18+j,18],[10+j,10],[10+j,1]].map(f),[ink,gold,lemon][j]);
        gem(...f([11,6]),3,4,jade);
      }
    }
    gem(22,21,5,5,metal);
    for(let i=0;i<4;i++)line([20+i,10-i],[33+i,23-i],i%2?stone[2]:stone[3]);
    gem(29,14,5,8,stone);gem(29,14,2,4,metal);
    gem(38,5,tier+2,tier+3,stone);
    dot(29,12,white);dot(29,16,white);
  });
}
