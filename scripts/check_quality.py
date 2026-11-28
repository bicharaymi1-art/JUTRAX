from pathlib import Path
import re
import sys

root = Path("Assets/Scripts")
files = sorted(root.rglob("*.cs"))
classes = {}
errors = 0

print(f"=== JUTRAX PORTE 1 : ANALYSE STATIQUE ({len(files)} fichiers) ===")

for f in files:
    text = f.read_text()
    o, c = text.count("{"), text.count("}")
    if o != c:
        print(f"[ERREUR] Accolades déséquilibrées dans {f} ({o}/{c})")
        errors += 1

    for m in re.finditer(r"\b(class|interface|enum)\s+([A-Za-z0-9_]+)", text):
        name = m.group(2)
        if name in classes:
            print(f"[ERREUR] Type en double '{name}' dans {f} et {classes[name]}")
            errors += 1
        classes[name] = f

if errors == 0:
    print(f"SUCCÈS : {len(files)} scripts C# et {len(classes)} types validés sans erreur.")
    sys.exit(0)
else:
    print(f"ÉCHEC : {errors} erreur(s) détectée(s).")
    sys.exit(1)
