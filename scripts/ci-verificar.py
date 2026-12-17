#!/usr/bin/env python3
"""Ejecuta la puerta sin alterar su veredicto y conserva las salidas activas."""
from datetime import datetime
from pathlib import Path
from zoneinfo import ZoneInfo
import json
import os
import subprocess
import sys
import tempfile
import time

ROOT = Path(__file__).resolve().parent.parent
DEST = ROOT / 'tmp/puerta-ci'
DEST.mkdir(parents=True, exist_ok=True)
CHILDREN = DEST / 'salidas'
CHILDREN.mkdir(exist_ok=True)


def now():
    return datetime.now(ZoneInfo('America/Lima')).isoformat()


def git(*args):
    return subprocess.check_output(['git', *args], cwd=ROOT, text=True).strip()


def save(path, content):
    pending = path.with_suffix(path.suffix + '.parcial')
    pending.write_bytes(content)
    pending.replace(path)


if git('status', '--porcelain'):
    sys.exit('La puerta remota exige un árbol limpio antes de ejecutarse.')

metadata = {'commit': git('rev-parse', 'HEAD'), 'tree': git('rev-parse', 'HEAD^{tree}'),
            'inicio': now(), 'arbolLimpio': True,
            'ejecucion': os.environ.get('GITHUB_RUN_ID'),
            'intento': os.environ.get('GITHUB_RUN_ATTEMPT')}
save(DEST / 'metadata.json', (json.dumps(metadata, indent=2) + '\n').encode())
started = time.time()
opened = {}
seen = set()
last_checkpoint = 0
log = DEST / 'puerta.log'

with log.open('wb') as output, log.open('rb') as live:
    child = subprocess.Popen(['node', 'scripts/verificar.mjs'], cwd=ROOT,
                             stdout=output, stderr=subprocess.STDOUT)
    while True:
        for path in Path(tempfile.gettempdir()).glob('sillar-verificar-cmd-*/*.log'):
            if path in seen:
                continue
            try:
                if path.stat().st_mtime < started:
                    continue
                opened[path] = path.open('rb')
                seen.add(path)
            except FileNotFoundError:
                pass
        done = child.poll() is not None
        checkpoint = time.monotonic() - last_checkpoint >= 10
        for path, stream in list(opened.items()):
            removed = not path.exists()
            if done or removed or checkpoint:
                stream.seek(0)
                save(CHILDREN / (path.parent.name + '-' + path.name), stream.read())
            if done or removed:
                stream.close()
                del opened[path]
        if checkpoint:
            last_checkpoint = time.monotonic()
        sys.stdout.buffer.write(live.read())
        sys.stdout.buffer.flush()
        if done:
            break
        time.sleep(1)

metadata.update(fin=now(), salida=child.returncode,
                arbolLimpioAlFinal=not bool(git('status', '--porcelain')))
save(DEST / 'metadata.json', (json.dumps(metadata, indent=2) + '\n').encode())
save(DEST / 'salida.txt', f'{child.returncode}\n'.encode())
# No sustituye las seis etapas por el estado del supervisor. Propaga el rojo.
sys.exit(child.returncode if child.returncode >= 0 else 128 - child.returncode)
