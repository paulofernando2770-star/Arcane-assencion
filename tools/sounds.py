"""Síntese original determinística para as seis escolas. Depende de NumPy e FFmpeg."""
from pathlib import Path
import subprocess
import numpy as np

out = Path("mod/Sounds")
out.mkdir(parents=True, exist_ok=True)
sr = 32000
rng = np.random.default_rng(732)
notes = [391.995, 146.832, 293.665, 493.88, 185, 329.628]
for k, note in enumerate(notes):
    for hit in (False, True):
        name = ("Hit" if hit else "Cast") + str(k)
        t = np.arange(round(sr * (.34 if hit else .46))) / sr
        def env(x, length, attack=.002):
            return (1 - np.exp(-np.maximum(x, 0) / attack)) * np.exp(-np.maximum(x, 0) / length)
        def voice(f, fall=0., delay=0., length=.072, vibrato=0., attack=.002):
            x = t - delay
            phase = f * x + fall * .031 * (1 - np.exp(-x / .031))
            return np.sin(2*np.pi*phase + vibrato*np.sin(2*np.pi*f*2.01*x)) * env(x, length, attack)
        raw = rng.standard_normal(len(t))
        noise = np.convolve(raw, np.ones(7)/7, 'same')
        air = (raw - noise) * env(t, .013 if hit else .035)
        f = note * (.75 if hit else 1)
        # Água, estalo de fogo, duas cordas, sino, harmônicos escuros e cristal.
        if k == 0:
            y = voice(f, -f*.5) + .46*voice(2*f, -f*.6, .029) + .34*voice(1.5*f, -180, .065)
        elif k == 1:
            y = voice(f, 300, vibrato=.35) + noise*env(t, .055)*1.3 + .4*voice(2.02*f, 200, .012)
        elif k == 2:
            y = voice(f, 51, vibrato=.21) + .57*voice(f*1.5, 21, .023) + .27*voice(3*f, 240, .05)
        elif k == 3:
            y = voice(f, 0, length=.103) + .41*voice(f*2.72, 3, .004) + .25*voice(f*4, 9, .031)
        elif k == 4:
            y = voice(f, -89, vibrato=.53) + .6*voice(f*.986, -91, .004) + .32*voice(f*3.01, -150, .04)
        else:
            y = voice(f*1.5, 169) + .62*voice(2*f, -54, .017) + .36*voice(3*f, 47, .046)
        y += air*.14
        if hit:
            y = .62*y + voice(80+k*10, 200, length=.043) + noise*env(t, .021)*1.35
        else:
            y += .5*voice(f*.5, -54, attack=.009) + noise*env(t, .064, .014)*.41
        for delay, gain in [(.043,.14), (.079,.09)]:
            n = round(delay*sr)
            y[n:] += y[:-n]*gain
        y *= np.minimum(1, (t[-1]-t)*16)
        y = np.tanh(y) * .6
        data = np.asarray(y,dtype='<f4').tobytes()
        subprocess.run(["ffmpeg","-v","error","-y","-f","f32le","-ar",str(sr),"-ac","1","-i","-",
                        "-c:a","libvorbis","-q:a","4",str(out/(name+".ogg"))],input=data,check=True)
        data = subprocess.check_output(["ffmpeg","-v","error","-i",str(out/(name+".ogg")),"-f","f32le","-"])
        decoded = np.frombuffer(data,dtype="<f4")
        peak = np.abs(decoded).max()
        rms = np.sqrt(np.mean(decoded**2))
        assert .18 < peak < .88 and .035 < rms < .25 and abs(len(decoded)-len(t)) < 1024
        print(f"{name} {peak:.3f} pico, RMS {rms:.3f}")
