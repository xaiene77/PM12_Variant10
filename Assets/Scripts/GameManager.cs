using System.Collections.Generic;
using UnityEngine;

public sealed class GameManager : MonoBehaviour
{
    public readonly RobotProgram Program = new RobotProgram();
    public PlayerController Player {get; private set;}
    public Vector2 Pad {get; private set;}
    public int Rejected {get; private set;} = -1;
    float hintUntil;
    RobotView view;
    readonly Dictionary<string,Texture2D> textures = new Dictionary<string,Texture2D>();
#if UNITY_EDITOR
    [System.NonSerialized] public bool Testing;
    [System.NonSerialized] public Vector2 TestDirection;
#endif
    public static Vector2 World(float x,float y) { return new Vector2((x-640)/100f,(360-y)/100f); }
    GameObject Child(string label, float x,float y)
    {
        var item = new GameObject(label);
        item.transform.SetParent(transform,false);
        item.transform.position = World(x,y);
        return item;
    }
    void Awake()
    {
        Camera cam=Camera.main;
        if(!cam)
        {
            cam=new GameObject("Main Camera").AddComponent<Camera>();
            cam.tag="MainCamera";
        }
        cam.transform.position=new Vector3(0,0,-10);
        cam.orthographic=true;
        cam.orthographicSize=3.6f;
        cam.clearFlags=CameraClearFlags.SolidColor;
        cam.backgroundColor=new Color32(9,17,32,255);
        Application.targetFrameRate=60;
        for(int i=0;i<Board.Walls.GetLength(0);i++)
        {
            float w=Board.Walls[i,2],h=Board.Walls[i,3];
            var wall=Child("Wall "+i, Board.Walls[i,0]+w/2,Board.Walls[i,1]+h/2);
            wall.AddComponent<BoxCollider2D>().size=new Vector2(w,h)/100f;
        }
        for(int i=0;i<Board.X.Length;i++)
        {
            var obj=Child((i+1)+" "+Board.Names[i],Board.X[i],Board.Y[i]);
            var trigger=obj.AddComponent<CircleCollider2D>();
            trigger.isTrigger=true;
            trigger.radius=0.39f;
            var zone=obj.AddComponent<CommandZone>();
            zone.Owner=this;
            zone.Index=i;
        }
        Player=Child("Player",Board.StartX,Board.StartY).AddComponent<PlayerController>();
        Player.Owner=this;
        view=new RobotView(Draw);
        RestartGame();
    }
    public void RestartGame()
    {
        Program.Reset();
        Pad=Vector2.zero;
        Rejected=-1;
        hintUntil=0;
        Player.ResetPlayer();
        Physics2D.SyncTransforms();
    }
    public void Contact(int index)
    {
        var action=Program.Enter((RobotProgram.Command)index);
        if(action==RobotProgram.Response.Error)
        {
            Rejected=index;
            hintUntil=Time.time+2.6f;
        }
        if(action==RobotProgram.Response.Accepted) Rejected=-1;
        if(!Program.Playing) { Pad=Vector2.zero; Player.Stop(); }
    }
    float Scale {get {return Mathf.Min(Screen.width/1280f,Screen.height/720f);}}
    Vector2 Offset {get {return (new Vector2(Screen.width,Screen.height)-new Vector2(1280,720)*Scale)/2;}}
    Vector2 Local(Vector2 point)
    {
        point.y=Screen.height-point.y;
        return (point-Offset)/Scale;
    }
    public static Vector2 ReadPad(Vector2 pos)
    {
        int i=Board.Button(pos.x,pos.y);
        return i<0 ? Vector2.zero : new Vector2(Board.DX[i],Board.DY[i]);
    }
    void Update()
    {
        if(Time.time>=hintUntil) Rejected=-1;
        Pad=Vector2.zero;
        bool retry=Input.GetKeyDown(KeyCode.R);
        if(Input.touchCount>0)
        {
            for(int i=0;i<Input.touchCount;i++)
            {
                Touch finger=Input.GetTouch(i);
                if(finger.phase==TouchPhase.Ended || finger.phase==TouchPhase.Canceled) continue;
                var point=Local(finger.position);
                Pad+=ReadPad(point);
                retry |= finger.phase==TouchPhase.Began && Board.Retry(point.x,point.y);
            }
        }
        else if(Input.GetMouseButton(0) || Input.GetMouseButtonDown(0))
        {
            var point=Local(Input.mousePosition);
            Pad=ReadPad(point);
            retry |= Input.GetMouseButtonDown(0) && Board.Retry(point.x,point.y);
        }
        if(!Program.Playing)
        {
            Pad=Vector2.zero;
            if(retry) RestartGame();
        }
        else Player.SampleInput();
#if UNITY_EDITOR
        if(Input.GetKeyDown(KeyCode.F8))
            ScreenCapture.CaptureScreenshot("GameView_"+System.DateTime.Now.ToString("yyyyMMdd_HHmmss")+".png");
#endif
    }
    void Draw(string key,float x,float y)
    {
        Texture2D texture;
        if(!textures.TryGetValue(key,out texture))
        {
            texture=Resources.Load<Texture2D>("Art/"+key);
            textures.Add(key,texture);
        }
        GUI.DrawTexture(new Rect(x,y,texture.width,texture.height),texture);
    }
    void OnGUI()
    {
        if(Event.current.type!=EventType.Repaint || Screen.width<1 || Screen.height<1) return;
        var old=GUI.matrix;
        GUI.matrix=Matrix4x4.TRS(Offset,Quaternion.identity,new Vector3(Scale,Scale,1));
        Vector2 pos=Player.Body.position;
        view.Show(Program,640+100*pos.x,360-100*pos.y,Player.Direction.x,Player.Direction.y,Rejected,Time.time);
        GUI.matrix=old;
    }
}
