import { sprite } from './art.mjs';
// Emissive pixel animation. Frames face right. Luminous cores are sparse.
// Masks have no matte, and negative space lets terrain show through.
const {sin,cos,round,PI,floor,pow,sqrt,abs}=Math, T=PI*2;
const rgba=(rgb,alpha=1)=>rgb*256+round(255*Math.max(0,Math.min(1,alpha)));
function strip(name,w,h,paint) {
  sprite('Art/'+name,w,h*8,({dot})=>{
    for(let frame=0;frame<8;frame++){
      const t=frame*T/8;
      function px(x,y,c,a=1) {
        x=round(w/2+x); y=round(h/2+y);
        if(x>=0 && x<w && y>=0 && y<h && a>.04)dot(x,frame*h+y,rgba(c,a));
      }
      function oval(x,y,rx,ry,c,a=1){
        for(let i=-floor(rx);i<=rx;i++){
          const m=floor(ry*sqrt(1-(i/rx)**2));
          for(let j=-m;j<=m;j++)px(x+i,y+j,c,a);
        }
      }
      function curve(f,n,c,a=1,r=0){
        let p=f(0);
        for(let i=1;i<=n;i++){
          const u=i/n,q=f(u),m=Math.ceil(Math.max(1,abs(q[0]-p[0]),abs(q[1]-p[1])));
          const weight=typeof a==='function'?a(u):a, thickness=typeof r==='function'?r(u):r;
          for(let j=1;j<=m;j++){
            let x=p[0]+(q[0]-p[0])*j/m,y=p[1]+(q[1]-p[1])*j/m;
            if(thickness>=1)oval(x,y,thickness,thickness,c,weight);
            else px(x,y,c,weight);
          }
          p=q;
        }
      }
      function star(x,y,n,c,a=1) {
        for(let j=-n;j<=n;j++){px(x+j,y,c,a*(1-abs(j)/(n+1)));px(x,y+j,c,a*(1-abs(j)/(n+1)))}
        px(x,y,0xfffef4,a);
      }
      paint({t,frame,px,oval,curve,star,w,h});
    }
  });
}
const lime=0xc8ff6c, mint=0x51fbae, white=0xfffee3, gold=0xffcd46, cyan=0x51ffff, violet=0xb785ff;
strip('Bud',56,40,({t,curve,px,oval,star})=>{
  for(let i=0;i<4;i++){
    const a=t+i*Math.PI/2;
    curve(u=>[-24*u, sin(a+u*4)*(2+u*5)],30,i%2?0x32df9a:lime,u=>.8*(1-u),u=>2*(1-u));
  }
  for(const s of [-1,1]){
    let reach=10+4*sin(t);
    curve(u=>[5-18*u,s*(1+reach*sin(u*1.55))],22,0x249f7e,.8,u=>3*sin(u*PI));
    curve(u=>[5-18*u,s*(2+reach*sin(u*1.55))],22,mint,1,u=>2*sin(u*PI));
    curve(u=>[6-19*u,s*(2+reach*sin(u*1.55)-2*sin(u*PI))],18,lime);
    px(-17,reach*s,lime);
  }
  star(3,0,9,lime);oval(3,0,4,2,white);
});
strip('Vine',176,52,({t,curve,star,px})=>{
  const path=(u,s)=>[-87+174*u,s*(4*sin(u*19-t)+1.8*sin(u*27+t))*sin(PI*u)];
  for(const s of [-1,1]) {
    curve(u=>path(u,s),160,0x06625b,.88,2);
    curve(u=>path(u,s),160,s===1?mint:0x03bc87,.96,1);
    for(let i=0;i<7;i++){
      let v=.08+i*.13+(s===1?.04:0),[x,y]=path(v,s);
      let size=10+5*cos(i*3+t*s);
      curve(u=>[x+u*u*11,y+size*s*u],16,0x148b59,1,u=>3*(1-u));
      curve(u=>[x+u*u*11-1,y+size*s*u],16,lime,.98);
      px(x+11,y+(size+2)*s,white);
    }
  }
  curve(u=>path(u,1),160,lime,.88);
  for(let j=0;j<3;j++){const p=path((j+((t/T)%1))/3,1);star(...p,4,white)}
  for(let s of [-1,1])curve(u=>[86-u*21,s*9*(u*u)],24,lime,1,u=>2*sin(PI*u));
  star(84,0,5,white);
});
strip('Lune',64,64,({t,curve,star,px})=>{
  for(let j=0;j<4;j++){
    let d=j*1.53+t*.54;
    curve(u=>[1+cos(d+u)*25,sin(d+u)*25],30,j%2?violet:0xff89ec,u=>sin(u*PI)*.9);
  }
  for(let j=0;j<6;j++){
    const f=u=>[13+(-22)*cos(PI*(u-.5))**2+j*1.74*sin(u*PI),22*cos(PI*u)];
    curve(f,61,[0x412783,0x923cf2,0xd071ff,0xffb7ff,0xfff6ff,0xedeaff][j],1,1);
  }
  for(let j=0;j<3;j++){
    let d=t+j*2.1;star(5+cos(d)*7,8*sin(d),j===0?6:3,0xfcaaff);
  }
  for(let j=0;j<5;j++)px(-12-j*2,sin(j*3+t)*10,violet);
  star(-7,0,5,white);
});
strip('Tide',64,104,({t,curve,star,px})=>{
  for(let j=0;j<7;j++) {
    const f=u=>[-22+23*sin(PI*u)-2*j+2*cos(28*u+t)+sin(37*u-2*t),90*(u-.5)];
    curve(f,98,[0x76fbff,0x30e2ff,0x1990fc,0x255fe0,0x418cfb,0x4adeff,0x388aff][j],
      u=>.2+sin(PI*u)**.5*(.79-j*.073),1);
  }
  for(let i=-2;i<=2;i++){
    const y=i*16, x=-4-3*i*i;
    curve(u=>[x+sin(u*5+t*.4)*5-7*u,y+6*cos(5*u+t*.4)],24,0xd3ffff,u=>1-u*.88,1);
    for(let j=0;j<7;j++) {
      const a=t+j*3+i;
      px(x+3+9*cos(a),y+7*sin(a),j%2?cyan:0x3999ff);
    }
  }
  for(let j of [-1,1])star(-12,j*29+3*sin(t),4,0xaaffff);
  star(0,2*sin(t),6,0xddffff);
});
strip('Ray',256,36,({t,curve,star,px})=>{
  for(let s of [-1,1]){
    for(let k=0;k<2;k++)curve(u=>[u*255-128,s*((6+k*4)*sin(u*13+t)+sin(u*73-t)*3)*sin(PI*u)],255,k?0xf59645:gold,.65);
    for(let j=0;j<14;j++)px((j*19+round(28*t))%250-125,s*(6+sin(j*14+t)*4),gold);
    curve(u=>[u*255-128,s*4],255,0xff9832,.49,2);
  }
  curve(u=>[u*255-128,0],255,gold,1,3);
  curve(u=>[u*255-128,0],255,0xfffee9,1,1);
  for(let i=0;i<3;i++)star(((t/T+i)/3)*252-126,0,11,white);
});
strip('Ember',64,46,({t,curve,star,oval})=>{
  for(let j=0;j<6;j++){
    const a=j*1.23;
    curve(u=>[7-(31+5*sin(a+t))*u, sin(a+t-u*5)*(4+6*u)-u*u*6],40,
      [0xc53235,0xf34c27,0xff7326,0xff6d1a,0xffba37,0xffed87][j],u=>1-u*.94,u=>5*(1-u));
  }
  for(let i=0;i<3;i++)curve(u=>[cos(t+i*2.094+u)*12,sin(t+i*2.094+u)*12],22,gold,u=>1-u);
  oval(2,0,6,4,white);star(3,1,12,white);
});
strip('Nova',112,112,({t,curve,star})=>{
  for(let i=0;i<16;i++){
    const a=i*T/16;
    let size=43+6*cos(i*5+t), r=i%2?23:12;
    curve(u=>[(r+u*(size-r))*cos(a+.15*u),(r+u*(size-r))*sin(a+.15*u)],34,
      i%2?0xff9738:0xff5c2a,u=>.43+u*.57,u=>3.5*sin(u*PI));
    curve(u=>[(r+u*(size-r))*cos(a+.14*u),(r+u*(size-r))*sin(a+.14*u)],34,
      i%2?gold:white,u=>u);
    curve(u=>[(size-5*u)*cos(a+u*.266),(size-5*u)*sin(a+u*.266)],14,0xffb244,u=>1-u);
    if(i%2)star(size*cos(a),size*sin(a),4,gold);
  }
  for(let k=0;k<3;k++)curve(u=>[(40+4*sin(32*u+t*k)-k*3)*cos(T*u),(40+4*sin(32*u+t*k)-k*3)*sin(T*u)],244,[0xffed82,0xff943d,0xf64535][k],.7);
});
strip('Well',112,112,({t,curve,oval,star})=>{
  for(let i=0;i<5;i++){
    const a=t+i*T/5;
    for(let j=0;j<2;j++)curve(u=>[(49-u*36-j*4)*cos(a+2.54*u),(49-u*36-j*4)*sin(a+2.54*u)],80,
      j?0xfdbdff:0x9862fe,u=>u*.88+.12,u=>j?0:sin(u*2.1)*3);
    star(44*cos(a),44*sin(a),4,0xcbaaff);
  }
  oval(0,0,19,19,0x5d2cad,.87);
  oval(0,0,15,15,0x0c0526,.94);
  for(let i=0;i<2;i++)curve(u=>[17*cos(PI*u+t+PI*i),17*sin(PI*u+t+PI*i)],54,i?violet:0xffacfb,u=>u,1);
  for(let j=0;j<3;j++)curve(u=>[(u-.5)*92,(7-j)*sin(u*PI)+sin(8*u+t)-3],91,[violet,0xff8be8,white][j],u=>sin(u*PI));
  star(-20,2,5,0xffc3f8);
});
strip('Prism',84,46,({curve,t,star,px})=>{
  for(let i=-2;i<=2;i++) {
    const c=[0xa091ff,0x70c3ff,cyan,0x61ffbb,0xf2ff7f][i+2];
    curve(u=>[10-50*u,(i*4+6*cos(u*9+t+i))*sin(u*PI)],44,c,u=>1-u,u=>1.5*(1-u));
    px(-17+9*cos(t+i*4),i*7,c);
  }
  for(let j=0;j<4;j++){
    const a=t+T*j/4;curve(u=>[2+u*13*cos(a),u*13*sin(a)],16,j%2?0xd2fbff:cyan,u=>1-u);
  }
  star(6,0,11,white);
  star(-9,6*sin(t),4,cyan);
});
