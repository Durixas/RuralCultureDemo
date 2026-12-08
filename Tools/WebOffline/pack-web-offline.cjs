const fs = require('node:fs');
const fsp = require('node:fs/promises');
const path = require('node:path');
const { createHash } = require('node:crypto');
const { createGzip } = require('node:zlib');

const chunkSize = 6 * 1024 * 1024;
const payloads = [
  ['data', '.data', 'application/octet-stream'],
  ['framework', '.framework.js', 'application/javascript'],
  ['code', '.wasm', 'application/wasm'],
];

async function pack() {
  const [buildRootArgument, destinationArgument] = process.argv.slice(2);
  if (!buildRootArgument || !destinationArgument) {
    throw new Error('Usage: node pack-web-offline.cjs <Unity Web output> <new offline package directory>');
  }

  const buildRoot = path.resolve(buildRootArgument);
  const buildFiles = path.join(buildRoot, 'Build');
  const destination = path.resolve(destinationArgument);
  const resources = path.join(destination, 'WebOffline');
  const loaders = (await fsp.readdir(buildFiles)).filter(file => file.endsWith('.loader.js'));
  if (loaders.length !== 1) {
    throw new Error('Expected one .loader.js in the Unity Web Build folder.');
  }
  const loader = loaders[0];
  const buildName = loader.slice(0, -'.loader.js'.length);
  const sourceFiles = await Promise.all(payloads.map(async ([key, suffix, mime]) => {
    const file = path.join(buildFiles, buildName + suffix);
    const info = await fsp.stat(file).catch(error => {
      if (error.code !== 'ENOENT') throw error;
      throw new Error('Missing ' + file + '. Build Unity Web with Publishing > Compression Format set to Disabled.');
    });
    if (!info.isFile() || info.size === 0) throw new Error('Invalid build payload: ' + file);
    return { key, file, mime, size: info.size };
  }));
  const streamingAssets = await fsp.readdir(path.join(buildRoot, 'StreamingAssets')).catch(error => {
    if (error.code !== 'ENOENT') throw error;
    return [];
  });
  if (streamingAssets.length) {
    throw new Error('This build has StreamingAssets. Bundle those assets as Unity Resources before packaging for file://.');
  }

  await fsp.mkdir(destination, { recursive: true });
  if ((await fsp.readdir(destination)).length) throw new Error('The offline package destination must be empty.');
  await fsp.mkdir(resources);
  await fsp.copyFile(path.join(buildFiles, loader), path.join(resources, 'loader.js'));
  const manifest = {};
  for (const source of sourceFiles) {
    manifest[source.key] = await writePayload(source, resources);
  }
  const bootstrap = await fsp.readFile(path.join(__dirname, 'open-unity-offline.js'), 'utf8');
  await fsp.writeFile(path.join(resources, 'launch.js'), 'globalThis.ruralOfflineManifest = ' + JSON.stringify(manifest) + ';\n' + bootstrap);
  await fsp.copyFile(path.join(__dirname, 'unity-offline.html'), path.join(destination, '古村文化展示-离线试玩.html'));
  console.log('Offline package ready: ' + destination);
}

async function writePayload(source, destination) {
  const chunks = [];
  const input = fs.createReadStream(source.file);
  const rawHash = createHash('sha256');
  const gzip = createGzip({ level: 6 });
  input.on('data', block => rawHash.update(block));
  input.on('error', error => gzip.destroy(error));
  const encoded = input.pipe(gzip);
  let buffer = Buffer.allocUnsafe(chunkSize), used = 0, total = 0;

  async function flush() {
    if (!used) return;
    const index = chunks.length;
    const name = source.key + '-' + String(index+1).padStart(3, '0') + '.js';
    const base64 = buffer.toString('base64', 0, used);
    const sha256 = createHash('sha256').update(buffer.subarray(0, used)).digest('hex');
    await fsp.writeFile(path.join(destination, name), 'globalThis.ruralOfflineChunk(' + JSON.stringify(source.key) + ',' + index + ',"' + base64 + '");\n');
    chunks.push({ name, bytes: used, sha256 });
    total += used;
    used = 0;
  }

  try {
    for await (const block of encoded) {
      let cursor = 0;
      while (cursor < block.length) {
        const available = Math.min(block.length - cursor, chunkSize - used);
        block.copy(buffer, used, cursor, cursor + available);
        used += available;
        cursor += available;
        if (used === chunkSize) await flush();
      }
    }
    await flush();
  } finally {
    input.destroy();
    buffer = null;
  }
  console.log(source.key + ': ' + source.size + ' raw bytes, ' + total + ' gzip bytes, ' + chunks.length + ' script(s)');
  return { mime: source.mime, size: source.size, sha256: rawHash.digest('hex'), chunks };
}

pack().catch(error => { console.error(error.message); process.exitCode = 1; });
