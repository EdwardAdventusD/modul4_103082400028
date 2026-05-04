using System;

class PosisiKarakterGame
{
    public enum State
    {
        Berdiri,
        Jongkok,
        Tengkurap,
        Terbang
    }

    private State currentState;

    public PosisiKarakterGame()
    {
        currentState = State.Berdiri;
        Console.WriteLine("posisi standby");
    }

    public void UbahState(State newState)
    {
        currentState = newState;

        switch (currentState)
        {
            case State.Berdiri:
                Console.WriteLine("posisi standby");
                break;
            case State.Tengkurap:
                Console.WriteLine("posisi istirahat");
                break;
            case State.Jongkok:
                Console.WriteLine("posisi jongkok");
                break;
            case State.Terbang:
                Console.WriteLine("posisi terbang");
                break;
        }
    }
}