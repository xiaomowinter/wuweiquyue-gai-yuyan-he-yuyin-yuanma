const fs = require('fs');
const path = require('path');

const base = 'https://vres-d0gck8x1l629a2d67-1469138046.ap-shanghai.app.tcloudbase.com/voice';
const rawKey = process.env.VOICE_KEY || '';
const ub = process.env.VOICE_UB || '';
const hwid = process.env.VOICE_HWID || 'KZLM-SXFS-UYGZ';
const sha = '9320999faba9c37762f4fdaa9065e0759b84102f4f03cf6edc1d8f012991c33b';
const key = rawKey.toUpperCase().replace(/[^A-Z0-9]/g, '');
const outDir = process.env.VOICE_ACT_DIR || path.join(process.cwd(), 'activation');
fs.mkdirSync(outDir, { recursive: true });

async function post(route, bodyObj) {
  const r = await fetch(base + route, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json', 'User-Agent': 'Voice/1.0.0' },
    body: JSON.stringify(bodyObj),
    signal: AbortSignal.timeout(15000)
  });
  const text = await r.text();
  let j = null;
  try { j = JSON.parse(text); } catch {}
  return { http: r.status, text, json: j };
}

function summary(j) {
  if (!j || typeof j !== 'object') return { json: false };
  const out = { code: j.code, msg: j.msg };
  for (const k of Object.keys(j)) {
    if (['code','msg'].includes(k)) continue;
    const v = j[k];
    if (typeof v === 'string') out[k] = { type: 'string', length: v.length };
    else out[k] = { type: Array.isArray(v) ? 'array' : typeof v };
  }
  return out;
}

(async () => {
  if (!/^VOCS[A-Z0-9]{28}$/.test(key)) throw new Error('VOICE_KEY format check failed; normalized length=' + key.length);
  if (!/^[A-Z2-9]{8}$/.test(ub)) throw new Error('VOICE_UB format check failed');

  const actBody = { key, hwid, ver: '87', sha };
  let result = await post('/activate', actBody);
  fs.writeFileSync(path.join(outDir, 'activate_response.private.json'), result.text, { encoding: 'utf8', mode: 0o600 });
  console.log('activate ' + JSON.stringify(summary(result.json)));

  const isSuccess = result.json && result.json.code === 0 && typeof result.json.token === 'string';
  if (!isSuccess) {
    const ubBody = { key, hwid, ub, ver: '87' };
    result = await post('/selfunbind', ubBody);
    fs.writeFileSync(path.join(outDir, 'selfunbind_response.private.json'), result.text, { encoding: 'utf8', mode: 0o600 });
    console.log('selfunbind ' + JSON.stringify(summary(result.json)));
  }

  const j = result.json;
  if (j && typeof j.token === 'string') {
    fs.writeFileSync(path.join(outDir, 'token.private.txt'), j.token, { encoding: 'utf8', mode: 0o600 });
  }
  if (j && typeof j.rk === 'string') {
    fs.writeFileSync(path.join(outDir, 'rk_blob.private.txt'), j.rk, { encoding: 'utf8', mode: 0o600 });
  }
  const ok = !!(j && j.code === 0 && typeof j.token === 'string');
  console.log('result ' + JSON.stringify({ ok, hasToken: !!(j && typeof j.token === 'string'), hasRkBlob: !!(j && typeof j.rk === 'string') }));
  process.exitCode = ok ? 0 : 2;
})().catch(e => { console.error('activation_error=' + String(e.message || e)); process.exitCode = 1; });
