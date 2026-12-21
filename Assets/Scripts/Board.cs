using System;

// Координаты макета в пикселях 1280 × 720, начало в левом верхнем углу.
public static class Board
{
    public const int StartX = 124, StartY = 485;
    public const int Left = 42, Right = 900, Top = 116, Bottom = 618;
    public const int Radius = 22, Speed = 235;
    public static readonly int[] X = {207, 460, 460, 735, 735};
    public static readonly int[] Y = {252, 252, 486, 486, 252};
    public static readonly string[] Names = {"Старт","Взять","Нести","Положить","Отчёт"};
    public static readonly string[] Status = {"Ожидание","Готов к работе","Груз получен","В пути","Груз доставлен","Отчёт отправлен"};
    public static readonly int[,] Walls = {
        {Left-20,Top-20,20,Bottom-Top+40}, {Right,Top-20,20,Bottom-Top+40},
        {Left,Top-20,Right-Left,20}, {Left,Bottom,Right-Left,20},
        {146,354,174,32}, {596,354,184,32}
    };
    public static readonly int[] PadX = {1090,1090,986,1194};
    public static readonly int[] PadY = {345,553,449,449};
    public static readonly int[] DX = {0,0,-1,1};
    public static readonly int[] DY = {1,-1,0,0};
    public static int Button(float x,float y)
    {
        for(int i=0;i<4;i++)
            if(Math.Abs(x-PadX[i])<=48 && Math.Abs(y-PadY[i])<=48) return i;
        return -1;
    }
    public static bool Retry(float x,float y)
    {
        return x>=485 && x<=795 && y>=438 && y<=514;
    }
}
