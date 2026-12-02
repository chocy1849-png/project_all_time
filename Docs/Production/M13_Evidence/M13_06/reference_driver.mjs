import fs from "node:fs";
import {pathToFileURL} from "node:url";
const base = await (await fetch("http://127.0.0.1:19486/json/list")).json();
const tab = base.find(item => item.type === "page" && item.url === "about:blank");
const ws = new WebSocket(tab.webSocketDebuggerUrl);
await new Promise((resolve,reject) => {ws.onopen=resolve; ws.onerror=reject;});
let id = 0;
const pending = new Map();
ws.onmessage = ({data}) => {
  const result = JSON.parse(data);
  const call = pending.get(result.id);
  if (call) {
    pending.delete(result.id);
    if (result.error) call.reject(new Error(result.error.message));
    else call.resolve(result.result);
  }
};
const cdp = (method, params={}) => new Promise((resolve,reject) => {
  pending.set(++id, {resolve,reject});
  ws.send(JSON.stringify({id,method,params}));
});
async function evaluate(expression) {
  const result = await cdp("Runtime.evaluate",{expression,awaitPromise:true,returnByValue:true});
  if (result.exceptionDetails) throw new Error(result.exceptionDetails.text);
  return result.result.value;
}
const report = [];
const dest = "Temp/M1306Verification/browser";
fs.mkdirSync(dest,{recursive:true});
await cdp("Page.enable");
await cdp("Page.navigate",{url:pathToFileURL("Docs/DesignReferences/M13_06_Backlog_Concept/M13_06_Backlog_Concept.html").href});
for(let attempt=0;attempt<20;attempt++) {
  if(await evaluate("typeof demo === 'object'")) break;
  await new Promise(resolve=>setTimeout(resolve,150));
}
const entries = [
  [720,"latest","top"],[1080,"latest","top"],[900,"latest","middle"],
  [720,"short","latest"],[1080,"short","latest"],[1080,"empty","latest"],
  [1080,"long","latest"],[720,"dark","latest"]
];
for (const [height,state,position] of entries) {
  const width = height*16/9;
  await cdp("Emulation.setDeviceMetricsOverride",{width,height,deviceScaleFactor:1,mobile:false});
  const sample = await evaluate(`(async()=>{
    demo.render(${JSON.stringify(state)},${JSON.stringify(position)});
    await new Promise(r=>requestAnimationFrame(()=>requestAnimationFrame(r)));
    return {width:innerWidth,height:innerHeight,rows:document.querySelectorAll(".entry").length,
      scroll:document.querySelector(".viewport").scrollTop, horizontal:document.querySelector(".viewport").scrollWidth>document.querySelector(".viewport").clientWidth};
  })()`);
  if(sample.width!==width || sample.height!==height || sample.horizontal) throw new Error(JSON.stringify(sample));
  const shot=await cdp("Page.captureScreenshot",{format:"png"});
  fs.writeFileSync(`${dest}/${state}_${position}_${height}.png`,Buffer.from(shot.data,"base64"));
  report.push({state,position,...sample});
}
const interaction=await evaluate(`(async()=>{
  demo.render("latest","latest");
  await new Promise(r=>requestAnimationFrame(()=>requestAnimationFrame(r)));
  const log=document.querySelector(".viewport");
  const newest=log.scrollTop;
  document.querySelector("#first").click();
  const top=log.scrollTop;
  document.querySelector("#last").click();
  const returned=log.scrollTop;
  document.dispatchEvent(new KeyboardEvent("keydown",{key:"Escape",bubbles:true}));
  const closed=document.querySelector("#stage").classList.contains("closed");
  document.querySelector("#reopen").click();
  await new Promise(r=>requestAnimationFrame(()=>requestAnimationFrame(r)));
  return {newest,top,returned,closed,reopened:!document.querySelector("#stage").classList.contains("closed"),reopenedScroll:log.scrollTop};
})()`);
if(!interaction.closed || !interaction.reopened || interaction.newest<=0 || interaction.top!==0 ||
  interaction.returned!==interaction.newest || interaction.reopenedScroll!==interaction.newest) throw new Error(JSON.stringify(interaction));
fs.writeFileSync(`${dest}/browser.json`,JSON.stringify({report,interaction},null,2));
ws.close();
