#!/usr/bin/env python3
"""Build and validate the static Ontology Archive Pages artifact."""
import json, os, shutil, subprocess, sys
from html.parser import HTMLParser
from pathlib import Path
from urllib.parse import urlparse
ROOT=Path(__file__).resolve().parents[1]
SOURCE=ROOT/"site"
OUTPUT=ROOT/"_site"
class Audit(HTMLParser):
    def __init__(self):
        super().__init__(); self.lang=False; self.title=False; self.title_open=False; self.title_text=False; self.refs=[]; self.bad_images=[]
    def handle_starttag(self,tag,attrs):
        a=dict(attrs)
        if tag=="html": self.lang=bool(a.get("lang"))
        if tag=="title": self.title_open=True
        if tag=="img" and "alt" not in a: self.bad_images.append(a.get("src","unknown"))
        for key in ("href","src"):
            value=a.get(key)
            if not value: continue
            parsed=urlparse(value)
            if parsed.scheme or parsed.netloc or value.startswith("#"): continue
            if parsed.path: self.refs.append(parsed.path)
    def handle_endtag(self,tag):
        if tag=="title": self.title_open=False; self.title=True
    def handle_data(self,data):
        if self.title_open and data.strip(): self.title_text=True
def main():
    if not SOURCE.is_dir(): print("Missing site source directory",file=sys.stderr); return 1
    if OUTPUT.exists(): shutil.rmtree(OUTPUT)
    shutil.copytree(SOURCE,OUTPUT)
    index=OUTPUT/"index.html"
    if not index.is_file(): print("Missing site/index.html",file=sys.stderr); return 1
    html=index.read_text(encoding="utf-8")
    audit=Audit(); audit.feed(html); errors=[]
    required_markers = {
        'id="cinematic"': "Five-beat cinematic arrival is required.",
        'id="cinematic-skip"': "The arrival must offer Skip / Explore now.",
        'id="cinematic-replay"': "The Archive must offer Replay arrival.",
        'id="deck-controls"': "Fixed-stage room navigation is required.",
        'id="deck-position"': "The room position indicator is required."
    }
    for marker, message in required_markers.items():
        if marker not in html: errors.append(message)
    experience_path=OUTPUT/"experience.json"
    try:
        experience=json.loads(experience_path.read_text(encoding="utf-8"))
        for key in ("destinationId","repository","purpose","ownership","beats","proof","interactionMode","controls","accessibility","handoffs"):
            if key not in experience: errors.append(f"Experience declaration is missing '{key}'.")
        if len(experience.get("beats", [])) != 5: errors.append("Experience declaration must define the five shared cinematic beats.")
        allowed_claims={"implemented","verified-per-exact-workflow-run","illustrative","planned","fictional framing"}
        for proof in experience.get("proof", []):
            if proof.get("classification") not in allowed_claims:
                errors.append(f"Unsupported proof classification: {proof.get('classification')!r}")
    except (OSError, json.JSONDecodeError) as error:
        errors.append(f"Experience declaration is missing or invalid: {error}")

    if not audit.lang: errors.append("Root HTML element must declare lang.")
    if not audit.title or not audit.title_text: errors.append("Document must have a non-empty title.")
    if audit.bad_images: errors.append("Images missing alt text: "+", ".join(audit.bad_images))
    if 'class="jazz-hands"' not in html: errors.append("The visible Jazz Hands signature is required.")
    if 'href="https://trentbest.github.io/StoryBuilder/"' not in html: errors.append("The Jazz Hands signature must return to the StoryBuilder Archive.")
    for ref in audit.refs:
        if ref == "build-info.json": continue  # generated later in this build
        target=(OUTPUT/ref.lstrip("/")).resolve()
        if not target.is_relative_to(OUTPUT.resolve()): errors.append(f"Reference escapes artifact: {ref}")
        elif not target.is_file(): errors.append(f"Broken local reference: {ref}")
    for name in ("styles.css","archive.js","experience.json"):
        if not (OUTPUT/name).is_file(): errors.append(f"Missing required asset: {name}")
    if (OUTPUT/"archive.js").is_file():
        node=shutil.which("node")
        if node is None and os.getenv("CI","").lower() == "true":
            errors.append("Node.js is required in CI to syntax-check the Archive interaction script.")
        elif node is None:
            print("Node.js unavailable; skipping the optional local JavaScript syntax check.")
        else:
            result=subprocess.run([node,"--check",str(OUTPUT/"archive.js")],capture_output=True,text=True)
            if result.returncode != 0: errors.append("Archive JavaScript syntax check failed: "+result.stderr.strip())
    if (OUTPUT/"styles.css").is_file():
        stylesheet=(OUTPUT/"styles.css").read_text(encoding="utf-8")
        if "prefers-reduced-motion:reduce" not in stylesheet and "prefers-reduced-motion: reduce" not in stylesheet:
            errors.append("Archive styles must respect prefers-reduced-motion.")
    if (OUTPUT/"archive.js").is_file():
        script=(OUTPUT/"archive.js").read_text(encoding="utf-8")
        for marker in ("cinematic-skip","cinematic-replay","ArrowRight","ArrowLeft","build-info.json"):
            if marker not in script: errors.append(f"Archive interaction script is missing required behavior marker: {marker}")
    if errors:
        print("Pages validation failed:",file=sys.stderr)
        for error in errors: print(" - "+error,file=sys.stderr)
        return 1
    repo=os.getenv("GITHUB_REPOSITORY","TrentBest/TheSingularityWorkshop.Ontology")
    run=os.getenv("GITHUB_RUN_ID","local")
    metadata={"repository":repo,"sourceRef":os.getenv("GITHUB_REF","local"),"sourceSha":os.getenv("GITHUB_SHA","working-tree"),"workflowRunId":run,"workflowRunAttempt":os.getenv("GITHUB_RUN_ATTEMPT","1"),"workflowRunUrl":f"{os.getenv('GITHUB_SERVER_URL','https://github.com')}/{repo}/actions/runs/{run}","artifact":"ontology-archive-static-site","status":"built-and-validated","note":"Build provenance only; not a domain test result or deployment authorization."}
    (OUTPUT/"build-info.json").write_text(json.dumps(metadata,indent=2)+"\n",encoding="utf-8")
    experience["sourceRevision"]=metadata["sourceSha"]
    experience["buildEvidence"]={"classification":"verified","scope":"static Pages artifact assembly and validation only","workflowRunUrl":metadata["workflowRunUrl"],"workflowRunId":run,"artifact":metadata["artifact"]}
    (OUTPUT/"experience.json").write_text(json.dumps(experience,indent=2)+"\n",encoding="utf-8")
    print(f"Validated index.html and {len(audit.refs)} local references. Artifact: {OUTPUT}")
    return 0
if __name__=="__main__": raise SystemExit(main())
