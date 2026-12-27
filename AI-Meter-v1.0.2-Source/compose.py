from pathlib import Path
import re
root=Path(__file__).resolve().parent
def read(name):return ((root.parent/name if (root.parent/name).exists() else root/'references'/name)).read_text(encoding="utf-8-sig")
dash=read('ai-meter-dashboard-mockup.html')
task=read('ai-meter-taskbar-concepts.html')
units='\n'.join(x for x in task.splitlines() if x.startswith('<div class="appunit'))
units=re.sub(r'\d+%', '—', units.replace('claude error','claude'))
css=task.split('<style>')[1].split('</style>')[0]
css=''.join(x+'}' for x in css.split('}') if x.startswith((':root','.taskbar{','.appunit','.mark','.openai','.claude','.gemini','.label','.meterstack','.meterline','.week','.numbers','.mode-','.top-labels','.no-words','.light')))
css=re.sub(r'width:\d+%','width:0',css)
dash=re.sub(r'width:\d+%;background:linear-gradient','width:0;background:linear-gradient',dash)
dash=dash.replace('</style>',css+(root/'style.css').read_text(encoding='utf8')+'</style>').replace('AI Meter - Taskbar panel design','AI Meter 1.1').replace('AI Meter taskbar mockup','AI Meter')
dash=dash.replace('<span class="sample">PANEL PREVIEW</span>','<button class="sample" id="mini">MINI PANEL</button>').replace('Resets in 6h 24m','v1.1')
dash=re.sub('<div class="status">.*?</div>', '<button class="status">Sign in</button>',dash)
dash=re.sub(r'\d+%<small>','—<small>',dash)
dash=dash.replace('Last checked: just now','No live connection').replace('<b>Refresh</b>','<button id="manage">Accounts</button>').replace('All percentages are sample values. Some providers may not offer weekly limits.','Sign in on the provider website. Open Accounts to set up Gemini sync.')
dash=dash.replace('Version 1.0.0 (design placeholder)','Version 1.1').replace('Sign in, reconnect, or disconnect accounts','Connect or disconnect providers')
dash=dash.replace('class="toggle on"','class="toggle"',1)
dash=dash.replace('Taskbar choices shown as a design preview','When weekly display is off, the second meter stays visible but dimmed.')
rows=''.join(task.splitlines()[14:18]).replace('strong','label')
dash=dash.replace('<h3>Limit display</h3>','<h3>Limit display</h3>'+rows)
dash=re.sub('<div class="row"><div><label>Logo and name.*?</div></div>','',dash)
dash=dash.replace('</main>', '''</main><div class="taskbar mode-both" id="strip" role="button" tabindex="0" aria-label="Return to panel">'''+units+'''</div>
<dialog><div class="heading"><h2>Provider accounts</h2><button id="done">Done</button></div>
<div id="accounts"></div><p class="hint">Claude uses the session started here. For Gemini, turn on Developer mode in Chrome or Edge extensions, load the extension folder using Load unpacked, then open Settings &gt; Usage Limits in Gemini. Disconnect stops updates in AI Meter.</p><p id="feedback" aria-live="polite"></p></dialog>''')
dash=dash.replace('Version 1.1<','Version 1.0.2<').replace('v1.1<','v1.0.2<')
dash=dash.replace('<h3>Panel placement</h3>','<h3>Panel placement</h3><div class="row"><div><label for="monitor">Monitor</label><small id="displayInfo">Mini panel display</small></div><select class="select" id="monitor"><option value="">Primary display</option></select></div>')
dash=dash.replace('<article class="provider gpt">','<div id="empty" class="setting-group"><h3>Connect your first account</h3><p>Only connected providers appear here.</p><button>Manage accounts</button></div><article class="provider gpt">').replace('id="manage">Accounts','id="manage">Manage accounts').replace('Provider accounts</h2>','Manage accounts</h2>')
dash=re.sub(r'<div class="note">Sign in on the provider website.*?</div>', '',dash)
import base64
def icon(size):return 'data:image/png;base64,'+base64.b64encode((root/'extension'/f'icon{size}.png').read_bytes()).decode()
dash=dash.replace('</head>','<link rel="icon" href="'+icon(32)+'"></head>').replace('<div class="brandmark">M</div>','<img class="brandmark" alt="" src="'+icon(128)+'">')
dash=dash.replace('AI Meter 1.1</title>', 'AI Meter 1.0.2</title>').replace("Today's and weekly limits","Connected usage limits")
dash=dash.replace('</script>', '\n'+(root/'app.js').read_text(encoding='utf8')+'</script>')
(root/'index.html').write_text(dash,encoding='utf8')


