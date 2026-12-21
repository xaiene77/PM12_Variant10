#if UNITY_EDITOR
using UnityEngine;
using System.Collections;
using System.IO;
public sealed class GameViewRunner: MonoBehaviour
{
    GameManager game;
    RobotProgram P {get{return game.Program;}}
    Vector2 Pos {get{Vector2 v=game.Player.Body.position;return new Vector2(640+100*v.x,360-100*v.y);}}
    void Log(string line){File.AppendAllText("Evidence/log.txt",line+"\n");}
    void Check(bool ok,string name)
    {
        Log((ok?"PASS ":"FAIL ")+name+"  "+P.Count+"/5  "+P.Errors+"/3  "+P.Result+" "+Pos);
        if(!ok){game.TestDirection=Vector2.zero;game.Testing=false;throw new System.Exception(name);}
    }
    IEnumerator Shot(int n)
    {
        yield return new WaitForEndOfFrame();
        // Сохраняем видимую часть Game View в пропорциях игрового поля.
        int unit=Mathf.Min(Screen.width/16,Screen.height/9);
        int w=unit*16,h=unit*9;
        var snap=new Texture2D(w,h,TextureFormat.RGB24,false);
        snap.ReadPixels(new Rect((Screen.width-w)/2,(Screen.height-h)/2,w,h),0,0);
        snap.Apply();
        File.WriteAllBytes("Evidence/"+n+".png",snap.EncodeToPNG()); Destroy(snap);
    }
    IEnumerator Walk(int x,int y)
    {
        for(int i=0;i<380;i++)
        {
            Vector2 d=new Vector2(x,y)-Pos;
            if(d.magnitude<3.6f || !P.Playing)break;
            game.TestDirection=new Vector2(Mathf.Abs(d.x)>3?Mathf.Sign(d.x):0,Mathf.Abs(d.y)>3?-Mathf.Sign(d.y):0);
            yield return new WaitForFixedUpdate();
        }
        game.TestDirection=Vector2.zero;
        yield return new WaitForFixedUpdate();
        if(P.Playing && Vector2.Distance(Pos,new Vector2(x,y))>7)Check(false,"Path "+x+","+y);
    }
    IEnumerator FreezeAndReset()
    {
        var before=Pos;
        var count=P.Count;var errors=P.Errors;
        game.TestDirection=Vector2.right;
        yield return new WaitForSeconds(.3f);
        Check(Vector2.Distance(Pos,before)<0.01f && P.Count==count && P.Errors==errors && game.Player.Direction==Vector2.zero,"Input blocked");
        game.TestDirection=Vector2.zero;
        game.RestartGame();
        yield return new WaitForSeconds(.2f);
        Check(Vector2.Distance(Pos,new Vector2(124,485))<0.01f && P.Playing && P.Count==0 && P.Errors==0 && !P.HasBox && !P.OnPlatform && game.Rejected<0 && game.Player.Body.linearVelocity==Vector2.zero,"Full reset");
    }
    IEnumerator Start()
    {
        yield return null;
        game=Object.FindAnyObjectByType<GameManager>();
        game.Testing=true;
        Log("Game View "+Screen.width+" x "+Screen.height);
        yield return new WaitForSeconds(5);
        Check(Vector2.Distance(Pos,new Vector2(124,485))<0.01f && P.Playing && P.Count==0 && P.Errors==0,"Idle 5s");
        yield return Shot(4);
        for(int i=0;i<4;i++)
        {
            Vector2 initial=Pos;
            game.TestDirection=GameManager.ReadPad(new Vector2(Board.PadX[i],Board.PadY[i]));
            yield return new WaitForSeconds(.17f);
            if(i==0)yield return Shot(3);
            Check(Vector2.Dot(Pos-initial,new Vector2(Board.DX[i],-Board.DY[i]))>12,"Pad "+i);
            game.TestDirection=Vector2.zero;
            yield return new WaitForFixedUpdate();yield return new WaitForFixedUpdate();
            Check(game.Player.Body.linearVelocity==Vector2.zero,"Release "+i);
        }
        game.TestDirection=Vector2.one;yield return new WaitForSeconds(.08f);
        Check(Mathf.Abs(game.Player.Body.linearVelocity.magnitude-2.35f)<.01f,"Diagonal");
        game.TestDirection=Vector2.left;yield return new WaitForSeconds(.75f);
        Check(Pos.x>=62 && Pos.x<68,"Left wall");
        game.TestDirection=Vector2.zero;
        yield return Walk(65,178);yield return Walk(735,178);yield return Walk(735,252);
        Check(P.Errors==1 && P.Count==0 && P.Playing,"Early report");
        yield return Shot(10);
        yield return new WaitForSeconds(.3f);
        Check(P.Errors==1,"Stay on trigger");
        yield return Walk(735,156);yield return Walk(735,252);
        Check(P.Errors==2 && P.Count==0 && P.Playing,"Repeated wrong command");
        yield return Shot(6);
        yield return Walk(735,156);yield return Walk(735,252);
        Check(P.Errors==3 && P.Result==RobotProgram.Outcome.Lost,"Loss");
        yield return Shot(12);yield return FreezeAndReset();
        yield return Walk(110,252);yield return Walk(207,252);
        Check(P.Count==1 && P.Errors==0,"Start");
        yield return Shot(5);
        yield return Walk(110,252);yield return Walk(207,252);
        Check(P.Count==1 && P.Errors==0,"Already completed");
        yield return Walk(376,252);yield return Walk(376,486);yield return Walk(460,486);
        Check(P.Count==1 && P.Errors==1 && !P.HasBox,"Carry before Take");
        yield return Shot(8);
        yield return Walk(460,252);
        Check(P.Count==2 && P.HasBox && P.Errors==1,"Take");
        yield return Shot(7);
        yield return Walk(460,486);
        Check(P.State==RobotProgram.Phase.Carrying && P.HasBox,"Carry");
        yield return Walk(735,486);
        Check(P.Count==4 && P.OnPlatform && !P.HasBox && P.Playing,"Drop");
        yield return Shot(9);
        yield return Walk(844,486);yield return Walk(844,252);yield return Walk(735,252);
        Check(P.Count==5 && P.Errors==1 && P.Result==RobotProgram.Outcome.Won,"Report wins immediately");
        yield return Shot(11);yield return FreezeAndReset();yield return Shot(13);
        game.Testing=false;Log("COMPLETE");
        Debug.Log("PM12 checks complete. See Evidence/log.txt");
        UnityEditor.EditorApplication.isPlaying=false;
    }
}
#endif
