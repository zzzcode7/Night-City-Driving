package game.nightcity.driving;
import android.webkit.*;
public class Game extends android.app.Activity {
 WebView w;
 public void onCreate(android.os.Bundle b){super.onCreate(b);w=new WebView(this);setContentView(w);w.setKeepScreenOn(true);WebSettings s=w.getSettings();s.setUseWideViewPort(true);s.setJavaScriptEnabled(true);s.setDomStorageEnabled(true);s.setAllowFileAccess(false);s.setAllowContentAccess(false);w.loadUrl("file:///android_asset/index.html");}
 public void onWindowFocusChanged(boolean f){super.onWindowFocusChanged(f);if(f)getWindow().getDecorView().setSystemUiVisibility(5894);}
 protected void onPause(){w.onPause();w.pauseTimers();super.onPause();}
 protected void onResume(){super.onResume();w.resumeTimers();w.onResume();}
}
