const {app,BrowserWindow}=require('electron'),path=require('path');let win;
const test=process.argv.includes('--check-game');
app.whenReady().then(async()=>{
win=new BrowserWindow({show:false,width:1280,height:800,autoHideMenuBar:true,icon:path.join(__dirname,'game.ico'),webPreferences:{sandbox:true,contextIsolation:true,nodeIntegration:false}});
win.webContents.setWindowOpenHandler(()=>({action:'deny'}));win.webContents.on('will-navigate',e=>e.preventDefault());
win.webContents.session.setPermissionRequestHandler((w,p,cb)=>cb(p==='fullscreen'));
win.webContents.session.webRequest.onBeforeRequest({urls:['http://*/*','https://*/*']},(_,cb)=>cb({cancel:true}));
await win.loadFile(path.join(__dirname,'index.html'));
if(test){const result=await win.webContents.executeJavaScript(`document.querySelector('#tutorialDone').click();document.querySelector('#freeBtn').click();document.querySelector('#startBtn').click();[document.querySelector('#rosterSize').textContent,document.body.classList.contains('in-race')]`);require('fs').writeFileSync(path.join(app.getPath('temp'),'ncd-portable-check.json'),JSON.stringify(result));app.quit();return}
win.maximize();win.show();});app.on('window-all-closed',()=>app.quit());
