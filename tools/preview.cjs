// Visual QA of the draw calls emitted by tests/Preview.cs.
// Usage: node tools/preview.cjs <temporary directory of captured commands>
const {createCanvas,loadImage}=require('@napi-rs/canvas');
const {readFileSync,writeFileSync}=require('node:fs');
const dir=process.argv[2], read=n=>JSON.parse(readFileSync(dir+'/'+n+'.json','utf8'));
const paths={},tints={};
const rgb=([r,g,b,a])=>'rgba('+[r,g,b,a/255].join(',')+')';
const ink=['#84e398','#6ee2b3','#deb2ff','#6cdcff','#ffd271','#ff9c61','#d5a2ff','#85faec'];
const labels=['Broto Celeste','Ferrão Real','Lua Cativa','Maré Astral','Meridiano','Sol de Vidro','Coroa do Vazio','Oitava'];
const names=['Sprout','Thorn','Lune','Tide','Meridian','Sun','Void','Octave'];
async function get(path,r=255,g=255,b=255){
    const img=paths[path]??=await loadImage('mod/'+path+'.png');
    if(r===255&&g===255&&b===255)return img;
    const key=path+[r,g,b].join('_');
    if(tints[key])return tints[key];
    const c=createCanvas(img.width,img.height),ctx=c.getContext('2d');
    ctx.drawImage(img,0,0);ctx.globalCompositeOperation='source-in';ctx.fillStyle='rgb('+[r,g,b].join(',')+')';ctx.fillRect(0,0,img.width,img.height);
    return tints[key]=c;
}
function back(c){
    const x=c.getContext('2d');x.imageSmoothingEnabled=false;
    const g=x.createLinearGradient(0,0,c.width,c.height);g.addColorStop(0,'#0b1328');g.addColorStop(.5,'#101021');g.addColorStop(1,'#1e1632');
    x.fillStyle=g;x.fillRect(0,0,c.width,c.height);return x;
}
async function page(i){
    let c=createCanvas(1080,552),ctx=back(c);
    async function draw([[x,y,w,h],item,children]){
        if(item)switch(item[0]){
            case 'panel':
                ctx.fillStyle=rgb(item[1]);ctx.strokeStyle=rgb(item[2]);ctx.lineWidth=2;
                ctx.beginPath();ctx.roundRect(x,y,w,h,9);ctx.fill();ctx.stroke();break;
            case 'image':
                ctx.drawImage(await get(item[1]),x,y,w,h);break;
            case 'text':
                let [,str,scale,center,col]=item;
                ctx.font='bold '+(19*scale)+'px "DejaVu Sans"';ctx.fillStyle=rgb(col);
                ctx.textBaseline='middle';ctx.textAlign=center?'center':'left';
                ctx.fillText(str,x+w*center,y+h*.5+1,w-2);break;
        }
        for(const child of children)await draw(child);
    }
    await draw(read('page'+i));
    writeFileSync(dir+'/book'+i+'.png',c.toBuffer('image/png'));
}
async function main(){
    for(let i=0;i<5;i++)await page(i);
    const commands=read('commands'),d=createCanvas(1280,786),ctx=back(d);
    ctx.fillStyle='#f5d7a4';ctx.font='bold 29px "DejaVu Serif"';
    ctx.fillText('Grimório Vivo',36,47);
    ctx.fillStyle='#a3afce';ctx.font='bold 16px "DejaVu Sans"';ctx.textAlign='right';
    ctx.fillText('ARCANE ASCENSION    /    0.4.0       •       SIMULAÇÃO DOS FEITIÇOS',1242,44);
    for(let i=0;i<8;i++){
        const x=30+618*(i%2),y=75+175*Math.floor(i/2);
        ctx.save();ctx.translate(x,y);
        ctx.fillStyle='#121931';ctx.strokeStyle='#333752';ctx.beginPath();ctx.roundRect(0,0,601,162,12);ctx.fill();ctx.stroke();
        ctx.fillStyle=ink[i];ctx.textAlign='left';ctx.font='bold 19px "DejaVu Sans"';
        ctx.fillText(labels[i],20,30);
        ctx.fillStyle='#242f4e';ctx.fillRect(22,98,551,1);
        for(let j=0;j<70;j++) {
            ctx.fillStyle=j%5?'#242f4e':'#3d486a';ctx.fillRect(21+j*8,97,1,j%5?3:7);
        }
        ctx.drawImage(await get(names[i]),9,65,64,64);
        if(i===7){ctx.fillStyle='#87a7ba';ctx.fillRect(523,58,3,96);ctx.fillStyle='#475378';ctx.fillRect(527,57,5,98)}
        ctx.restore();
    }
    const one=async(frame,still)=>{
        const paper=createCanvas(1280,786),p=paper.getContext('2d');
        p.imageSmoothingEnabled=false;p.drawImage(d,0,0);
        for(let i=0;i<8;i++){
            const x=30+618*(i%2),y=75+175*Math.floor(i/2);
            const index=still?[20,16,20,19,9,21,29,24][i]:(frame+([0,2,0,0,0,4,1,0][i]))%commands[i].length;
            p.save();p.translate(x,y);p.beginPath();p.rect(0,0,600,162);p.clip();
            for(let [name,mx,my,srcY,w,h,r,g,b,alpha,angle,ox,oy,sx,sy] of commands[i][index]){
                const img=await get(name,r,g,b);
                p.save();const fit=[.99,.99,.99,.89,.99,.78,.78,.9][i];
                p.translate(22+mx*1.5,88+(my-92)*(i===7?.75:1.05));p.rotate(angle);
                p.scale(sx*1.46*fit,sy*1.46*fit);p.globalAlpha=alpha/255;
                p.drawImage(img,0,srcY,w,h,-ox,-oy,w,h);p.restore();
            }
            p.restore();
        }
        writeFileSync(dir+'/'+(still?'still':'f'+String(frame).padStart(3,'0'))+'.png',paper.toBuffer('image/png'));
    };
    await one(0,true);
    for(let frame=0;frame<144;frame++)await one(frame,false);
}
main().catch(e=>{console.error(e);process.exitCode=1});
