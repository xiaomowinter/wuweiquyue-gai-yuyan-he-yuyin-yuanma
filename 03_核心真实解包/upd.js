/*
 * Voice -- 游戏本体更新器 (独立版, 不经过启动器)
 *
 * 用法:
 *   node upd.js                  只检查, 不下载
 *   node upd.js --go             检查 + 需要就下载
 *   node upd.js --go --url <清单URL>   指定清单地址 (默认取本地清单的 release id)
 *   node upd.js --root "D:\...\live"   指定游戏目录
 *
 * 原理: 调用腾讯 riot patch sdk (patch.node 2.17 引擎), 和登录器更新游戏用的是同一个引擎、
 *       同一个 CDN、同一个 valorant.db, 只是不经过 2.13 登录器 (它读不了新清单)。
 *
 * 输出:
 *   INFO|...
 *   CHECK|状态|需要下载字节|文件数
 *   PROGRESS|阶段|百分比|文本
 *   NOTE|...
 *   RESULT|错误码|错误信息|秒数
 *   DONE
 */

const fs = require("fs");
const path = require("path");

const argv = process.argv.slice(2);
let doGo = false, urlArg = null, rootArg = null, cacheArg = null;
for (let i = 0; i < argv.length; i++) {
  if (argv[i] === "--go") doGo = true;
  else if (argv[i] === "--url") urlArg = argv[++i];
  else if (argv[i] === "--root") rootArg = argv[++i];
  else if (argv[i] === "--cache") cacheArg = argv[++i];
}

const DB = "C:/ProgramData/tencent/valorant.live/valorant.db";
const MANIFEST = "C:/ProgramData/tencent/valorant.live/valorant.manifest";
const DEFAULT_ROOT = "D:\\WWQY\\Tencent Games\\VALORANT\\live";

function out(l) { console.log(l); }
function info(t) { out("INFO|" + String(t).replace(/[\r\n]+/g, " ")); }

let sdk = null, sdkPath = null;
const sdkCandidates = [
  path.join(__dirname, "patch.node"),
  path.join(__dirname, "sdk", "patch.node"),
  path.join(__dirname, ".build", "sdk", "patch.node"),
  path.join(__dirname, "..", "配音开发3.0", ".build", "sdk", "patch.node"),
];
for (const c of sdkCandidates) {
  try { sdk = require(c); sdkPath = c; break; } catch (e) { }
}
if (!sdk) {
  out("RESULT|98|加载 patch.node 失败 (找过: " + sdkCandidates.join(" ; ") + ")");
  out("DONE");
  process.exit(98);
}
info("引擎版本 " + sdk.rp_version());

// 游戏目录
let installRoot = rootArg || DEFAULT_ROOT;
if (!fs.existsSync(path.join(installRoot, "ShooterGame"))) {
  out("RESULT|96|找不到游戏目录: " + installRoot + " (用 --root 指定)");
  out("DONE");
  process.exit(96);
}
info("游戏目录 " + installRoot);

// 清单地址: 优先参数, 否则用本地清单的 release id
function localReleaseUrl() {
  try {
    const b = fs.readFileSync(MANIFEST);
    if (b.length >= 28 && b.toString("ascii", 0, 4) === "RMAN") {
      let id = 0n;
      for (let i = 23; i >= 16; i--) id = (id << 8n) | BigInt(b[i]);
      const hex = id.toString(16).toUpperCase().padStart(16, "0");
      return { id: hex, url: "https://cdn.val.qq.com/channels/china-public/releases/" + hex + ".manifest" };
    }
  } catch (e) { }
  return null;
}
const local = localReleaseUrl();

// 启动器日志里带服务器下发的最新清单地址 (areas.manifest_url), 优先用它 —— 这样补丁日不用手动填
function latestFromLauncherLog() {
  try {
    const p = path.join(process.env.APPDATA || "", "ACLOS", "logs", "main.log");
    const st = fs.statSync(p);
    const len = Math.min(st.size, 2 * 1024 * 1024);
    const fd = fs.openSync(p, "r");
    const buf = Buffer.alloc(len);
    fs.readSync(fd, buf, 0, len, st.size - len);
    fs.closeSync(fd);
    const txt = buf.toString("utf8");
    const re = /manifest_url["']?\s*:\s*["']([^"']+\.manifest)["']/g;
    let m, last = null;
    while ((m = re.exec(txt)) !== null) last = m[1];
    return last;
  } catch (e) { return null; }
}
const fromLog = latestFromLauncherLog();
const releaseUrl = urlArg || fromLog || (local && local.url);
if (!releaseUrl) {
  out("RESULT|95|取不到清单地址 (本地清单缺失, 用 --url 指定)");
  out("DONE");
  process.exit(95);
}
info("清单 " + releaseUrl);

// tags: 盘上所有语言 + ace (不在 tags 里的语言包会被引擎删掉)
function collectTags() {
  const t = new Set(["ace"]);
  try {
    const paks = path.join(installRoot, "ShooterGame", "Content", "Paks");
    for (const f of fs.readdirSync(paks)) {
      const m = /^(.+?)_Audio-WindowsClient\.pak$/.exec(f);
      if (m) t.add(m[1]);
    }
  } catch (e) { }
  if (t.size === 1) t.add("en_US");
  return Array.from(t);
}
const tags = collectTags();
info("tags: " + tags.join(" "));

const EXCLUDE = [
  "ShooterGame/Saved/",
  "ShooterGame/Binaries/Win64/Config/",
  "ShooterGame/Binaries/Win64/GVoiceLog",
  "ShooterGame/Binaries/Win64/AntiCheatExpert/ids2.dat",
  "ShooterGame/Binaries/Win64/AntiCheatExpert/csiw1.dat",
  "ShooterGame/Binaries/Win64/AntiCheatExpert/ace-base.sys",
  "ShooterGame/Binaries/Win64/AntiCheatExpert/*.df.z",
  "Engine/Programs/CrashReportClient/Saved/",
  "ShooterGame/Binaries/Win64/AntiCheatExpert/ace-game.sys",
  "ShooterGame/Binaries/Win64/GVoiceTQos",
  "ShooterGame/Binaries/Win64/AntiCheatExpert/xs.dat",
  "ShooterGame/Binaries/Win64/AntiCheatExpert/*.dmp.z",
];

const base = {
  release_url: releaseUrl,
  install_root: installRoot,
  database_filename: DB,
  manifest_filename: MANIFEST,
  install_tags: tags,
  update_tags: tags,
  max_download_speed: 0,
  force_repair: 0,
  exclude_patterns: EXCLUDE,
};
if (cacheArg) base.update_cache_dir = cacheArg;

const t0 = Date.now();
let finished = false;

// 取清单发布时间 (HEAD, 4 秒超时) —— 让用户知道"是拿哪天的清单在判断"
function fetchManifestTime(url, cb) {
  let done = false;
  function fin(v) { if (!done) { done = true; cb(v); } }
  try {
    const https = require("https");
    const req = https.request(url, { method: "HEAD", timeout: 4000 }, function (res) {
      const lm = res.headers["last-modified"] || null;
      res.resume();
      if (!lm) return fin(null);
      const d = new Date(lm);
      if (isNaN(d.getTime())) return fin(null);
      const bj = new Date(d.getTime() + 8 * 3600 * 1000);
      function p2(n) { return String(n).padStart(2, "0"); }
      fin(bj.getUTCFullYear() + "-" + p2(bj.getUTCMonth() + 1) + "-" + p2(bj.getUTCDate())
        + " " + p2(bj.getUTCHours()) + ":" + p2(bj.getUTCMinutes()));
    });
    req.on("error", function () { fin(null); });
    req.on("timeout", function () { try { req.destroy(); } catch (e) { } fin(null); });
    req.end();
  } catch (e) { fin(null); }
}

// 登录器日志里有没有"停机维护" —— 维护期新补丁通常还没下发
function launcherSaysMaintenance() {
  try {
    const p = path.join(process.env.APPDATA || "", "ACLOS", "logs", "main.log");
    const st = fs.statSync(p);
    const len = Math.min(st.size, 300 * 1024);
    const fd = fs.openSync(p, "r");
    const buf = Buffer.alloc(len);
    fs.readSync(fd, buf, 0, len, st.size - len);
    fs.closeSync(fd);
    return buf.toString("utf8").indexOf("停机维护") >= 0;
  } catch (e) { return false; }
}

// 测试钩子: 设 VOICE_UPD_TEST=1 时只输出假进度, 用来验证界面进度条 (不下载任何东西)
if (process.env.VOICE_UPD_TEST === "1") {
  info("测试模式: 模拟下载进度");
  let p = 0;
  const timer = setInterval(function () {
    p += 5;
    out("PROGRESS|2|" + p + "| 20480 MB · 12.3 MB/s · 还剩 5 分");
    if (p >= 100) {
      clearInterval(timer);
      out("RESULT|0||8");
      out("DONE");
      process.exit(0);
    }
  }, 300);
  return;
}

// 第一步: 检查 (先报清单时间, 再判断)
fetchManifestTime(releaseUrl, function (mt) {
  if (mt) info("清单时间 " + mt + " (北京时间) —— 软件就是按这份清单判断的");
  const maint = launcherSaysMaintenance();
  if (maint) info("登录器日志显示当前处于【停机维护】, 新补丁可能还没下发, 过一会重启登录器再看");
  runCheck(mt, maint);
});

function runCheck(manifestTime, maint) {
sdk.rp_check(Object.assign({}, base, {
  ready_function: function () { },
  progress_function: function () { },
  log_function: function () { },
  result_function: function (result, errMsg, data) {
    data = data || {};
    if (result !== 0) {
      out("CHECK|ERROR|" + (errMsg || result));
      out("RESULT|" + result + "|" + (errMsg || "") + "|" + Math.round((Date.now() - t0) / 100) / 10);
      out("DONE");
      process.exit(result === 0 ? 0 : 1);
      return;
    }
    // out_of_date = 版本落后(需要更新); inconsistent = 文件与清单不符(可能是切语言/文字导致的, 不算版本更新)
    const need = (data.out_of_date ? 1 : 0);
    out("CHECK|" + (need ? "NEED" : "OK") + "|" + (data.bytes_to_download || 0) + "|" + (data.files_to_write || 0));
    if (!need && data.inconsistent) {
      info("提示: 有 " + (data.missing_file_count || 0) + " 个缺失 / " + (data.extra_file_count || 0) + " 个多余文件 (切语言或切文字留下的, 不影响版本判定)");
    }
    if (!need) {
      if (manifestTime) info("已是最新版本 (依据 " + manifestTime + " 的清单), 不需要更新");
      else info("已是最新版本, 不需要更新");
      if (maint) info("提示: 现在服务器在维护, 如果官方说今天有新版本, 等维护结束再检查");
      out("RESULT|0||" + Math.round((Date.now() - t0) / 100) / 10);
      out("DONE");
      process.exit(0);
    }
    const gb = ((data.bytes_to_download || 0) / 1073741824).toFixed(2);
    info("需要下载 " + gb + " GB, 文件 " + (data.files_to_write || 0) + " 个");
    if (!doGo) {
      info("只检查模式 (加 --go 才会下载)");
      out("RESULT|0||" + Math.round((Date.now() - t0) / 100) / 10);
      out("DONE");
      process.exit(0);
    }
    patch(tags);
  },
}));
}

// 第二步: 下载
function patch(tags) {
  const t1 = Date.now();
  let lastPct = -1, lastEmit = Date.now();
  sdk.rp_patch(Object.assign({}, base, {
    ready_function: function () { info("下载会话已建立"); },
    result_function: function (result, errMsg, data) {
      finished = true;
      out("RESULT|" + result + "|" + (errMsg || "") + "|" + Math.round((Date.now() - t1) / 100) / 10);
      out("DONE");
      process.exit(result === 0 ? 0 : 1);
    },
    progress_function: function (phase, progress, info2) {
      let pct = typeof progress === "number" ? progress : 0;
      if (pct <= 1.001) pct = pct * 100;
      pct = Math.round(pct * 10) / 10;
      if (pct >= lastPct + 1 || phase >= 3) {
        lastPct = pct; lastEmit = Date.now();
        let extra = "";
        if (info2 && typeof info2.bytes_to_download === "number" && info2.bytes_to_download > 0) {
          extra = Math.round(info2.bytes_to_download / 1048576) + " MB";
        }
        out("PROGRESS|" + phase + "|" + pct + "|" + extra);
      }
    },
    log_function: function (type, i) {
      const s = typeof i === "string" ? i : JSON.stringify(i || {});
      if (/failed|error|Removing/i.test(s)) info(s.slice(0, 240));
    },
  }));
  setInterval(function () {
    if (finished) return;
    if (Date.now() - lastEmit < 2500) return;
    lastEmit = Date.now();
    info("写盘校验中 " + Math.round((Date.now() - t1) / 1000) + "s");
  }, 2000);
}

setTimeout(function () {
  out("RESULT|97|超时 (60 分钟)");
  out("DONE");
  process.exit(97);
}, 60 * 60 * 1000);
