/*
 * Voice  --  语言包下载器 (v45)
 *
 * 用法（由 Voice.exe / aclos_cli.exe 自动调用）：
 *   node dl.js <releaseUrl> <installRoot> <dbPath> <manifestPath> <tag1> [tag2 ...]
 *
 * 它加载同目录下的 rpatch.dll / patch.node（腾讯 riot patch sdk 2.17 引擎版），
 * 用 rp_patch 把 tags 指定的语言包下到游戏 Paks 目录，并维护 valorant.db 的分块表。
 *
 * v45: PROGRESS 里带实时 MB/s 和剩余秒数；tags 由调用方决定 (只放一个语言 = 极速模式)。
 *      SDK 的 progress 在下载阶段是 0..1 的比例、收尾阶段直接给 100 ⇒ 这里统一换算成百分数；
 *      写盘/校验那段 SDK 不给任何回调，用 NOTE 行每 2 秒报一次"还在干活"，免得看着像卡死。
 *
 * 输出（stdout，供调用方逐行解析）：
 *   LOG|文本
 *   PROGRESS|阶段|百分比|文本
 *   NOTE|文本                            (没有新进度时的"仍在处理"提示)
 *   RESULT|错误码|错误信息|秒数|json     (错误码 0 = 成功)
 *   DONE
 */

const path = require("path");

const args = process.argv.slice(2);
if (args.length < 5) {
  console.log("RESULT|99|参数不足: 需要 <releaseUrl> <installRoot> <dbPath> <manifestPath> <tag...>");
  console.log("DONE");
  process.exit(99);
}
const releaseUrl = args[0], installRoot = args[1], dbPath = args[2], manifestPath = args[3];

const tags = args.slice(4).filter(Boolean);

function out(line) { console.log(line); }
function log(text) { out("LOG|" + String(text).replace(/[\r\n]+/g, " ")); }

let sdk;
try {
  sdk = require(path.join(__dirname, "patch.node"));
} catch (e) {
  out("RESULT|98|加载 patch.node 失败: " + (e && e.message ? e.message : e));
  out("DONE");
  process.exit(98);
}

log("SDK 版本 " + sdk.rp_version());
log("目标语言: " + tags.join(" "));
log("游戏目录: " + installRoot);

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

let lastPctByPhase = {}, lastT = Date.now(), lastBytes = 0, rate = 0, basis = "";
const t0 = Date.now();
let phase2Start = 0, lastEmitAt = Date.now(), finished = false;

function mb(n) { return Math.round(n / 1048576); }

sdk.rp_patch({
  release_url: releaseUrl,
  install_root: installRoot,
  database_filename: dbPath,
  manifest_filename: manifestPath,
  install_tags: tags,
  update_tags: tags,
  max_download_speed: 0,
  force_repair: 0,
  exclude_patterns: EXCLUDE,
  ready_function: function () { log("下载会话已建立"); },
  result_function: function (result, errMsg, data) {
    finished = true;
    const secs = Math.round((Date.now() - t0) / 100) / 10;
    out("RESULT|" + result + "|" + (errMsg || "") + "|" + secs + "|" + JSON.stringify(data || {}));
    out("DONE");
    process.exit(result === 0 ? 0 : 1);
  },
  progress_function: function (phase, progress, info) {
    // SDK 给的 progress: 下载阶段(2)是 0..1 的比例, 收尾阶段(3)直接给 100 ⇒ 统一换算成百分数
    const raw = typeof progress === "number" ? progress : 0;
    const pct = Math.round((raw <= 1.001 ? raw * 100 : raw) * 10) / 10;
    if (phase === 2 && phase2Start === 0) phase2Start = Date.now();
    let total = 0, done = 0, b = "";
    if (info && typeof info === "object") {
      if (typeof info.bytes_to_download === "number" && info.bytes_to_download > 0) { total = info.bytes_to_download; done = info.downloaded_bytes || 0; b = "dl"; }
      else if (typeof info.bytes_to_write === "number" && info.bytes_to_write > 0) { total = info.bytes_to_write; done = info.written_bytes || 0; b = "wr"; }
      else if (typeof info.bytes_to_read === "number" && info.bytes_to_read > 0) { total = info.bytes_to_read; done = info.read_bytes || 0; b = "rd"; }
    }
    if (b !== basis) { basis = b; lastBytes = 0; lastT = Date.now(); rate = 0; }
    const now = Date.now(), dt = (now - lastT) / 1000;
    if (dt >= 0.4) {
      const d = done - lastBytes;
      if (d >= 0) {
        const inst = (d / 1048576) / dt;
        rate = rate > 0 ? (rate * 0.6 + inst * 0.4) : inst;
      }
      lastT = now; lastBytes = done;
    }
    // 下载阶段用"平均速度"更诚实: 写盘/校验那几十秒也算进分母, 免得读数是下载瞬间的虚高值
    if (phase === 2 && phase2Start > 0 && done > 0) {
      const el = (now - phase2Start) / 1000;
      if (el >= 2) rate = (done / 1048576) / el;
    }
    if (pct >= (lastPctByPhase[phase] === undefined ? -10 : lastPctByPhase[phase] + 1) || phase >= 3) {
      lastPctByPhase[phase] = pct;
      let extra = "";
      if (total > 0) extra = " (" + mb(total) + " MB)";
      if (rate > 0.05) {
        extra += " · " + rate.toFixed(1) + " MB/s";
        if (total > 0 && done > 0 && done < total) {
          const left = (total - done) / 1048576 / rate;
          extra += " · 还剩 " + (left >= 60 ? Math.round(left / 60) + " 分" : Math.max(1, Math.round(left)) + " 秒");
        }
      }
      out("PROGRESS|" + phase + "|" + pct + "|" + extra);
      lastEmitAt = Date.now();
    }
  },
  log_function: function (type, info) {
    const s = typeof info === "string" ? info : JSON.stringify(info || {});
    if (/Wrote .*-byte file|Removing|File does not exist|failed|error/i.test(s)) log(s.slice(0, 300));
  },
});

// 2.5 秒没有新进度就报一句"还在干活" —— SDK 写盘/校验那段不给任何回调, 否则界面上看着像卡死
setInterval(function () {
  if (finished) return;
  if (Date.now() - lastEmitAt < 2500) return;
  lastEmitAt = Date.now();
  out("NOTE|写盘校验中 " + Math.round((Date.now() - t0) / 1000) + "s");
}, 2000);

setTimeout(function () {
  out("RESULT|97|超时 (30 分钟)");
  out("DONE");
  process.exit(97);
}, 30 * 60 * 1000);
