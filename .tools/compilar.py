# Uso: /opt/homebrew/bin/python3 .tools/compilar.py  (Unity cerrado o abierto, da igual; tarda segundos)
# Compila Assembly-CSharp y Assembly-CSharp-Editor con el Roslyn de Unity (sin abrir el editor).
import re, subprocess, sys, glob, os
P = os.path.expanduser('~/AutoMundoAR')
OUT = os.path.join(P, 'Temp', 'compilar'); os.makedirs(OUT, exist_ok=True)
UNITY = '/Applications/Unity/Hub/Editor/6000.5.7f1/Unity.app/Contents'
DOTNET = UNITY + '/Resources/Scripting/DotNetSdk/dotnet'
CSC = glob.glob(UNITY + '/Resources/Scripting/DotNetSdkRoslyn/csc.dll') or glob.glob(UNITY + '/**/Roslyn/bincore/csc.dll', recursive=True)
CSC = CSC[0]

def datos(csproj):
    s = open(os.path.join(P, csproj)).read()
    refs = re.findall(r'<HintPath>(.*?)</HintPath>', s)
    defs = re.search(r'<DefineConstants>(.*?)</DefineConstants>', s).group(1)
    proyectos = re.findall(r'<ProjectReference Include="(.*?)"', s)
    lang = re.search(r'<LangVersion>(.*?)</LangVersion>', s)
    return refs, defs, proyectos, lang.group(1) if lang else 'latest'

def compilar(nombre, csproj, fuentes, extra):
    refs, defs, proyectos, lang = datos(csproj)
    salida = os.path.join(OUT, nombre + '.dll')
    rsp = os.path.join(OUT, nombre + '.rsp')
    with open(rsp, 'w') as f:
        f.write('-target:library\n-nologo\n-nostdlib\n-nowarn:CS0649,CS0169,CS0414\n')
        f.write(f'-langversion:{lang}\n-define:{defs}\n-out:"{salida}"\n')
        for r in refs + extra:
            f.write(f'-r:"{r}"\n')
        for src in fuentes:
            f.write(f'"{src}"\n')
    r = subprocess.run([DOTNET, CSC, '@' + rsp], cwd=P, capture_output=True, text=True)
    errores = [l for l in r.stdout.splitlines() if ': error' in l or ': warning' in l and 'AutoMundo' in l]
    print(f'== {nombre}: código {r.returncode}')
    print('\n'.join(errores[:60]))
    return salida, r.returncode

def fuentes(editor):
    todas = glob.glob(P + '/Assets/**/*.cs', recursive=True)
    return [f for f in todas if ('/Editor/' in f) == editor and '/Plugins/' not in f]

# Referencias a otros ensamblados del proyecto (Unity.Pipeline, etc.) ya compilados por Unity.
biblio = glob.glob(P + '/Library/ScriptAssemblies/*.dll')
otros = [d for d in biblio if not os.path.basename(d).startswith('Assembly-CSharp')]
runtime, c1 = compilar('Assembly-CSharp', 'Assembly-CSharp.csproj', fuentes(False), otros)
editor, c2 = compilar('Assembly-CSharp-Editor', 'Assembly-CSharp-Editor.csproj', fuentes(True), otros + [runtime])
sys.exit(c1 or c2)
