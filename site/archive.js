(() => {
const examples={
scalar:{kicker:"SIMPLE ADDRESS SPACE",title:"A single integer can be enough.",description:"A compact OntologyIndex can remain scalar when the model needs only one dimension. No universal layer count is imposed.",code:"OntologyIndex(42)",foot:"Rank: 1 · Scalar: yes · Meaning comes from the owning ontology.",values:["42"],caption:"ONE INTEGER"},
space:{kicker:"ORDERED COORDINATES",title:"Dimensions add context.",description:"An ontology can choose an ordered coordinate tuple. Rank is determined by that model, not by a global restriction in the generic contract.",code:"OntologyIndex.Create(2, 14, 7, 3)",foot:"Rank: 4 · Scalar: no · Coordinate order is significant.",values:["02","14","07","03"],caption:"FOUR DIMENSIONS"},
coexisting:{kicker:"INDEPENDENT IDENTITIES",title:"Knowledge worlds can coexist.",description:"An OntologySet can hold multiple definitions keyed by ontology identity and version. This is coexistence in one local in-memory registry—not nested composition, recursive resolution, or a distributed service.",code:"OntologySet → (42, 1.0.0) · (73, 2.1.0)",foot:"Registry: local in-memory contract · No nested composition or resolution.",values:["42","73"],caption:"SEPARATE ONTOLOGIES"}
};
const buttons=[...document.querySelectorAll("[data-world]")],visual=document.getElementById("visual");
const fields={kicker:document.getElementById("kicker"),title:document.getElementById("world-title"),description:document.getElementById("world-description"),code:document.getElementById("world-code"),foot:document.getElementById("world-foot")};
function select(key){const item=examples[key];if(!item)return;buttons.forEach(b=>{const active=b.dataset.world===key;b.classList.toggle("active",active);b.setAttribute("aria-pressed",String(active));});Object.entries(fields).forEach(([k,n])=>n.textContent=item[k]);visual.replaceChildren();item.values.forEach(v=>{const b=document.createElement("b");b.textContent=v;visual.append(b);});const c=document.createElement("small");c.textContent=item.caption;visual.append(c);}
buttons.forEach(b=>b.addEventListener("click",()=>select(b.dataset.world)));
})();

/* Shared five-beat arrival, fixed-stage room navigation, and exact artifact provenance. */
(() => {
const main=document.getElementById("main"),intro=document.getElementById("cinematic");
if(!main||!intro)return;
const rooms=[...main.querySelectorAll(":scope > section")];
const beatData=[
 ["01 · ARRIVAL","A world is more than its name.","The Workshop needs a way to give meaning a stable address—without forcing every knowledge world onto one map."],
 ["02 · PURPOSE","Identity before interpretation.","Ontology gives each model an explicit identity and version, then lets concepts occupy qualified semantic addresses."],
 ["03 · COMPOSITION","Independent worlds. Connected meaning.","Definitions can coexist; relationships can cross domain boundaries. Storage, runtime composition, and narrative canon remain with their owning systems."],
 ["04 · PROOF","Small contracts. Exact guarantees.","The package implements scalar and N-dimensional indexes, bounded row-major spaces, half-open ranges, and placement-neutral coverage metadata."],
 ["05 · HANDOFF","The Archive is yours to explore.","Choose a room, inspect the contracts, follow the evidence, and return to the Workshop when you are ready."]
];
let beat=0,room=0,timer=null;
const byId=id=>document.getElementById(id);
const count=byId("cinematic-count"),kicker=byId("cinematic-kicker"),title=byId("cinematic-title"),line=byId("cinematic-line"),progress=byId("cinematic-progress");
const prefersReduced=window.matchMedia&&window.matchMedia("(prefers-reduced-motion: reduce)").matches;
function paintBeat(){const b=beatData[beat];kicker.textContent=b[0];title.textContent=b[1];line.textContent=b[2];count.textContent=String(beat+1).padStart(2,"0")+" / 05";[...progress.children].forEach((n,i)=>n.classList.toggle("current",i===beat));}
function stopTimer(){if(timer!==null){clearTimeout(timer);timer=null;}}
function schedule(){stopTimer();if(!prefersReduced&&intro.classList.contains("visible"))timer=setTimeout(()=>{if(beat<4){beat++;paintBeat();schedule();}else enterRoom(0,true);},4500);}
function showIntro(){stopTimer();beat=0;paintBeat();document.body.classList.remove("archive-deck");document.body.classList.add("archive-intro");main.setAttribute("aria-hidden","true");intro.classList.add("visible");intro.setAttribute("aria-hidden","false");byId("cinematic-skip").focus();schedule();}
function enterRoom(index,focusRoom=false){stopTimer();intro.classList.remove("visible");intro.setAttribute("aria-hidden","true");document.body.classList.remove("archive-intro");document.body.classList.add("archive-deck");main.setAttribute("aria-hidden","false");room=Math.max(0,Math.min(index,rooms.length-1));rooms.forEach((node,i)=>{node.classList.toggle("active",i===room);node.setAttribute("aria-hidden",String(i!==room));});byId("deck-position").textContent="ROOM "+String(room+1).padStart(2,"0")+" / "+String(rooms.length).padStart(2,"0");byId("deck-previous").disabled=room===0;byId("deck-next").disabled=room===rooms.length-1;byId("deck-previous").setAttribute("aria-disabled",String(room===0));byId("deck-next").setAttribute("aria-disabled",String(room===rooms.length-1));rooms[room].scrollTop=0;if(focusRoom){const target=rooms[room].querySelector("h1,h2,h3")||rooms[room];target.setAttribute("tabindex","-1");target.focus({preventScroll:true});}}
function move(delta){enterRoom(room+delta);}
function addBuildConsole(){
 const host=document.querySelector(".hero-copy");if(!host)return;
 const card=document.createElement("div");card.className="build-console";card.innerHTML='<span class="console-mark" aria-hidden="true"></span><div><small>ARTIFACT TRACE / PAGES BUILD</small><strong id="build-state">Reading exact build provenance…</strong><a id="build-source" href="https://github.com/TrentBest/TheSingularityWorkshop.Ontology/actions">Inspect repository evidence ↗</a></div><p>Pages artifact validation is separate from package build/tests and from publication authorization.</p>';
 host.append(card);
 fetch("build-info.json",{cache:"no-store"}).then(r=>{if(!r.ok)throw new Error("provenance unavailable");return r.json();}).then(info=>{
  const state=byId("build-state"),link=byId("build-source");
  state.textContent="Artifact assembled · "+String(info.sourceSha||"unknown").slice(0,12);
  link.textContent="Run "+(info.workflowRunId||"unknown")+" · exact source revision ↗";
  link.href=info.workflowRunUrl||"https://github.com/TrentBest/TheSingularityWorkshop.Ontology/actions";
  link.title="Source SHA: "+(info.sourceSha||"not recorded");
 }).catch(()=>{byId("build-state").textContent="Local preview · provenance not available";byId("build-source").textContent="Open Pages workflow history ↗";});
}
byId("cinematic-previous").addEventListener("click",()=>{if(beat>0){beat--;paintBeat();schedule();}});
byId("cinematic-next").addEventListener("click",()=>{if(beat<4){beat++;paintBeat();schedule();}else enterRoom(0,true);});
byId("cinematic-skip").addEventListener("click",()=>enterRoom(0,true));
byId("deck-previous").addEventListener("click",()=>move(-1));
byId("deck-next").addEventListener("click",()=>move(1));
byId("cinematic-replay").addEventListener("click",showIntro);
document.addEventListener("keydown",event=>{
 if(intro.classList.contains("visible")){if(event.key==="Escape"){event.preventDefault();enterRoom(0,true);}return;}
 if(!document.body.classList.contains("archive-deck"))return;
 if(["INPUT","TEXTAREA","SELECT"].includes(document.activeElement?.tagName))return;
 if(event.key==="ArrowRight"){event.preventDefault();move(1);}
 else if(event.key==="ArrowLeft"){event.preventDefault();move(-1);}
 else if(event.key==="Home"){event.preventDefault();enterRoom(0);}
 else if(event.key==="End"){event.preventDefault();enterRoom(rooms.length-1);}
});
document.addEventListener("click",event=>{
 const anchor=event.target.closest("a[href^='#']");if(!anchor)return;
 const targetId=anchor.getAttribute("href").slice(1),target=document.getElementById(targetId);
 if(!target||!rooms.includes(target))return;
 event.preventDefault();enterRoom(rooms.indexOf(target));
});
rooms.forEach((node,i)=>{node.setAttribute("role","region");node.setAttribute("aria-label","Archive room "+(i+1));});
addBuildConsole();
if(prefersReduced){enterRoom(0);}else showIntro();
})();
