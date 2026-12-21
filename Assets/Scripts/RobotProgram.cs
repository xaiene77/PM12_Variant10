// Независимый от графики автомат команд. Индекс состояния равен числу принятых команд.
public sealed class RobotProgram
{
    public enum Phase { Waiting, Ready, Loaded, Carrying, Delivered, Reported }
    public enum Command { Start, Take, Carry, Drop, Report }
    public enum Outcome { Playing, Won, Lost }
    public enum Response { Accepted, Error, AlreadyDone, Locked }
    public const int Limit = 3;
    public const int Total = 5;
    public Phase State { get; private set; }
    public int Errors { get; private set; }
    public int Count { get { return (int)State; } }
    public Outcome Result { get; private set; }
    public bool Playing { get { return Result == Outcome.Playing; } }
    public bool HasBox { get { return State == Phase.Loaded || State == Phase.Carrying; } }
    public bool OnPlatform { get { return State == Phase.Delivered || State == Phase.Reported; } }

    public Response Enter(Command command)
    {
        if (!Playing) return Response.Locked;
        if ((int)command < Count) return Response.AlreadyDone;
        if ((int)command != Count)
        {
            if (++Errors >= Limit) Result = Outcome.Lost;
            return Response.Error;
        }
        switch (command)
        {
            case Command.Start: State = Phase.Ready; break;
            case Command.Take: State = Phase.Loaded; break;
            case Command.Carry: State = Phase.Carrying; break;
            case Command.Drop: State = Phase.Delivered; break;
            case Command.Report:
                State = Phase.Reported;
                Result = Outcome.Won;
                break;

        }
        return Response.Accepted;
    }

    public void Reset()
    {
        Errors = 0;
        State = Phase.Waiting;
        Result = Outcome.Playing;
    }
}

