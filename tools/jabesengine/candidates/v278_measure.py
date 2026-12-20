import time,subprocess,sys,resource,json,os
name=sys.argv[1]
s=time.perf_counter()
subprocess.run([sys.executable,'v278_run.py','--out','results/'+name+'.json']+sys.argv[2:],check=True)
dt=time.perf_counter()-s
meta=json.load(open('results/'+name+'.json'))
print(json.dumps(dict(wall_s=dt,peak_KiB=resource.getrusage(resource.RUSAGE_CHILDREN).ru_maxrss,rtx=meta['duration']/dt)))
