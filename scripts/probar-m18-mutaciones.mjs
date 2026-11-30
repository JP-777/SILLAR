// Controles negativos ejecutables: cada mutación debe poner roja su prueba física.
// Solo ejecutar sin otro compilador trabajando sobre SchoolService.cs.
import { readFileSync, writeFileSync, mkdirSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import { createHash } from 'node:crypto';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const source = path.join(root, 'backend/Sillar.Modules.SchoolCampaign/SchoolService.cs');
const original = readFileSync(source, 'utf8');
const output = path.join(root, 'tmp/cierre-web/m18-mutaciones');
mkdirSync(output, { recursive: true });
const cases = [
  ['descuento', 'input.DiscountPercent>=0&&input.DiscountPercent<=100&&decimal.Round(input.DiscountPercent,2)==input.DiscountPercent', 'true', 'Descuento_invalido'],
  ['version', 'Demand(season.Version==input.ExpectedVersion,', 'Demand(true,', 'Descuento_guarda'],
  ['historial', /^  db\.SeasonChanges\.Add\(.*\);$/m, '  // Mutación: rastro omitido.', 'Descuento_guarda'],
  ['reintento', 'if(old is not null){Demand', 'if(false){Demand', 'Reintento_no_duplica'],
  ['temporadas', 'x.Published&&x.StartsOn<=today&&x.EndsOn>=today', 'true', 'Lista_publica_filtra'],
  ['bandeja', 'InboxAsync(CancellationToken ct){await Author("read",ct);', 'InboxAsync(CancellationToken ct){', 'Bandeja_exige_permiso'],
  ['privacidad', 'return Detail(row!,false);', 'return Detail(row!,true);', 'Bandeja_exige_permiso'],
  ['productos', 'ProductsAsync(string text,CancellationToken ct){await Author("manage",ct);', 'ProductsAsync(string text,CancellationToken ct){', 'Productos_consulta'],
  ['cotizacion', '*(1-r.DiscountPercent/100)', '*1', 'Cotiza_descuento'],
  ['estados', 'Demand(valid,"Ese cambio', 'Demand(true,"Ese cambio', 'Estados_validos'],
  ['clave-ajena', 'AcceptAsync(string key,long version,CancellationToken ct){Demand(key.Length==64,"La solicitud no existe.",404);var hash=Hash(key);',
   'AcceptAsync(string key,long version,CancellationToken ct){Demand(key.Length==64,"La solicitud no existe.",404);var hash=await db.Requests.Where(x=>x.Status=="cotizada").Select(x=>x.AccessHash).FirstAsync(ct);', 'Aceptacion_rechaza'],
];
const results = [];
function run(name, filter) {
  const args = ['test', 'backend/Sillar.Modules.SchoolCampaign.Tests', '--no-restore', '--nologo', '-m:2'];
  if (filter) args.push('--filter', `FullyQualifiedName~${filter}`);
  const r = spawnSync('dotnet', args, { cwd: root, encoding: 'utf8', maxBuffer: 10_000_000 });
  const log = (r.stdout ?? '') + (r.stderr ?? '');
  writeFileSync(path.join(output, `${name}.log`), log);
  return { status: r.status, log };
}
try {
  const baseline = run('base');
  if (baseline.status !== 0 || !/Passed:\s+13/.test(baseline.log)) throw Error('La base debe pasar sus 13 pruebas antes de mutar.');
  for (const [name, search, replacement, filter] of cases) {
    const mutated = original.replace(search, replacement);
    if (mutated === original) throw Error(`No se encontró el punto de mutación: ${name}`);
    writeFileSync(source, mutated);
    const result = run(name, filter);
    // Un fallo de compilación o descubrimiento no acredita el control negativo.
    const red = result.status !== 0 && /Failed:\s+[1-9]/.test(result.log) && !/error CS\d+/.test(result.log);
    results.push({ control: name, rojoObservado: red });
    console.log(`${name}: ${red ? 'rojo observado' : 'NO ACREDITADO'}`);
    writeFileSync(source, original);
    if (!red) throw Error(`La prueba no detectó la mutación ${name}; revisar su registro.`);
  }
} finally {
  writeFileSync(source, original);
  writeFileSync(path.join(output, 'resultado.json'), JSON.stringify({
    fuenteRestauradaSha256: createHash('sha256').update(readFileSync(source)).digest('hex'), controles: results
  }, null, 2));
}
const restored = run('restaurado');
if (restored.status !== 0) throw Error('La suite restaurada no quedó verde.');
console.log('Fuente restaurada; 13 pruebas verdes, sin omisiones.');
