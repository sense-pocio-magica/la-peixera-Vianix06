namespace Tasca;

public class Peixera
{
    const int XMax = 19;
    const int YMax = 19;

    private List<BasePeix> peixos = new List<BasePeix>();
    private static Random rnd = new Random();

    public Peixera()
    {
        Inicialitzar();
    }

    private void Inicialitzar()
    {
        // 50 peixos mascles
        for(int i=0;i<50;i++)
            peixos.Add(new Peix(rnd.Next(20),rnd.Next(20),true,DireccioRandom()));

        // 50 peixos femelles
        for(int i=0;i<50;i++)
            peixos.Add(new Peix(rnd.Next(20),rnd.Next(20),false,DireccioRandom()));

        // 10 taurons mascles
        for(int i=0;i<10;i++)
            peixos.Add(new Tauro(rnd.Next(20),rnd.Next(20),true,DireccioRandom()));

        // 10 taurons femelles
        for(int i=0;i<10;i++)
            peixos.Add(new Tauro(rnd.Next(20),rnd.Next(20),false,DireccioRandom()));

        // 15 pops
        for(int i=0;i<15;i++)
            peixos.Add(new Pop(rnd.Next(20),rnd.Next(20),DireccioRandom()));

        // 6 tortugues
        for(int i=0;i<6;i++)
            peixos.Add(new Tortuga(rnd.Next(20),rnd.Next(20),rnd.Next(2)==0,DireccioRandom()));
    }

    private BasePeix.Direccio DireccioRandom()
    {
        return (BasePeix.Direccio)rnd.Next(4);
    }

    public void Simula(int rondes)
    {
        for(int r=0;r<rondes;r++)
        {
            MouTots();
            Interaccions();
            EliminaMorts();
        }
    }

    private void MouTots()
    {
        foreach(var p in peixos)
        {
            p.Mou(XMax,YMax);
        }
    }

    private void Interaccions()
    {
        List<BasePeix> nous = new List<BasePeix>();

        for(int i=0;i<peixos.Count;i++)
        {
            for(int j=i+1;j<peixos.Count;j++)
            {
                var p1 = peixos[i];
                var p2 = peixos[j];

                if(!p1.EstaViu() || !p2.EstaViu())
                    continue;

                if(p1.X == p2.X && p1.Y == p2.Y)
                {
                   
                    if(p1.Reproduirse(p2))
                    {
                        var fill = CrearFill(p1,p2);
                        if(fill != null)
                            nous.Add(fill);
                    }

                    
                    p1.Menja(p2);
                    p2.Menja(p1);
                }
            }
        }

        peixos.AddRange(nous);
    }

    private BasePeix? CrearFill(BasePeix p1, BasePeix p2)
    {
        bool sexe = rnd.Next(2) == 0;

        BasePeix.Direccio dir;

        do
        {
            dir = (BasePeix.Direccio)rnd.Next(4);
        }
        while(dir == p1.D || dir == p2.D);

        if(p1 is Peix)
            return new Peix(p1.X,p1.Y,sexe,dir);

        if(p1 is Tauro)
            return new Tauro(p1.X,p1.Y,sexe,dir);

        if(p1 is Tortuga)
            return new Tortuga(p1.X,p1.Y,sexe,dir);

        return null;
    }

    private void EliminaMorts()
    {
        peixos.RemoveAll(p => !p.EstaViu());
    }

    public void MostrarResultats()
    {
        int peix = 0;
        int taurons = 0;
        int pops = 0;
        int tortugues = 0;

        foreach(var p in peixos)
        {
            if(p is Peix) peix++;
            else if(p is Tauro) taurons++;
            else if(p is Pop) pops++;
            else if(p is Tortuga) tortugues++;
        }

        Console.WriteLine($"Peixos: {peix}");
        Console.WriteLine($"Taurons: {taurons}");
        Console.WriteLine($"Pops: {pops}");
        Console.WriteLine($"Tortugues: {tortugues}");
    }
}