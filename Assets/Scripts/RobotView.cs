using System;

// Слои интерфейса и поля используют один масштаб независимо от разрешения экрана.
public class RobotView
{
    readonly Action<string,float,float> draw;
    public RobotView(Action<string,float,float> render) { draw = render; }
    public void Show(RobotProgram p, float x,float y, float dx,float dy,int rejected,float t)
    {
        draw("Deck",0,0);
        draw("Phase"+p.Count,934,106);
        draw("Score"+p.Count,640,18);
        draw("Fails"+p.Errors,946,18);
        for(int i=0;i<5;i++)
        {
            string skin=i<p.Count ? "Done" : (i==rejected ? "Bad" : (i==p.Count?"Next":"Idle"));
            draw(skin+i,Board.X[i]-81,Board.Y[i]-72);
        }
        if(p.Count < 2) draw("Cargo",Board.X[1]+24,Board.Y[1]-47);
        if(p.OnPlatform) draw("Cargo",Board.X[3]+24,Board.Y[3]-47);
        for(int i=0;i<4;i++)
        {
            bool pressed=p.Playing && dx*Board.DX[i]+dy*Board.DY[i]>0.01f;
            draw((pressed?"Push":"Pad")+i,Board.PadX[i]-48,Board.PadY[i]-48);
        }
        draw("Shadow",x-40,y-9);
        float bob = p.Playing ? (float)Math.Sin(t*4)*2:0;
        draw("Robot",x-43,y-53+bob);
        if(p.HasBox) draw("Cargo",x-20,y-5+bob);
        if(rejected>=0 && p.Playing) draw("Error"+rejected,38,642);
        else draw("Hint"+p.Count,38,642);
        if(!p.Playing)
        {
            draw("Shade",0,0);
            draw(p.Result==RobotProgram.Outcome.Won?"Win":"Loss",340,148);
            draw("Total"+p.Count+p.Errors,408,355);
        }
    }
}
