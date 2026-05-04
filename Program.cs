using System;

class Program
{
    static void Main(string[] args)
    {
        // ====== TEST KodeBuah ======
        KodeBuah kb = new KodeBuah();
        Console.WriteLine("Kode Buah Apel: " + kb.getKodeBuah("Apel"));
        Console.WriteLine("Kode Buah Durian: " + kb.getKodeBuah("Durian"));
        Console.WriteLine();

        // ====== TEST PosisiKarakterGame ======
        PosisiKarakterGame karakter = new PosisiKarakterGame();

        karakter.UbahState(PosisiKarakterGame.State.Jongkok);
        karakter.UbahState(PosisiKarakterGame.State.Tengkurap);
        karakter.UbahState(PosisiKarakterGame.State.Terbang);
        karakter.UbahState(PosisiKarakterGame.State.Berdiri);
    }
}