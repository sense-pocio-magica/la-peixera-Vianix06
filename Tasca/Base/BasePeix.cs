namespace Tasca;

public abstract class BasePeix
{
public int X{get;  set;}
public int Y{get; set;}
public bool? Masculi { get; private set; }

protected static Random rnd = new Random();
protected bool Viu = true;

public enum Direccio 
    {
        adalt,
        abaix,
        dreta,
        esquerra
    }
public Direccio D{get; private set;} 

public BasePeix(int x, int y, bool? masculi, Direccio d)
{
    X = x;
    Y = y;
    Masculi = masculi;
    D = d;
}

   /* virtual public void Mou(int XMax,int YMax)
    {
         if(!EstaViu()) return;
        switch(D)
        {
        case Direccio.adalt:
                {
                if(Y == YMax)
                    {
                    Y = 0;
                    }
                else Y++;
                return; 
                }
         case Direccio.abaix:
                {
                if(Y == 0)
                    {
                    Y = YMax;
                    }
                else Y--;
                return; 
                }
         case Direccio.dreta:
                {
                if(X == XMax)
                    {
                    X = 0;
                    }
                else X++;
                return; 
                }
         case Direccio.esquerra:
                {
                if(X ==  0)
                    {
                    X = XMax;
                    }
                else X--;
                return; 
                }

        }        
    }*/

//Al utilitzar el modul en olvidem de tenir que retornar a pocicio 0 peroque la divisio de 20/20 el residu es 0 y sera la posicio.
virtual public void Mou(int XMax, int YMax)
{
    if(!EstaViu()) return;

    switch(D)
    {
        case Direccio.adalt:
            Y = (Y + 1) % (YMax + 1);
            break;

        case Direccio.abaix:
            Y = (Y - 1 + YMax + 1) % (YMax + 1);
            break;

        case Direccio.dreta:
            X = (X + 1) % (XMax + 1);
            break;

        case Direccio.esquerra:
            X = (X - 1 + XMax + 1) % (XMax + 1);
            break;
    }
}
virtual public bool Reproduirse(BasePeix altrepeix)
{
    if(!EstaViu() || !altrepeix.EstaViu())
        return false;

    if(Masculi == null || altrepeix.Masculi == null)
        return false;

    if(GetType() == altrepeix.GetType() && Masculi != altrepeix.Masculi)
        return true;

    return false;
}
    virtual public void Menja(BasePeix altrepeix)
{
    if(!EstaViu() || !altrepeix.EstaViu())
        return;

    if(Masculi == altrepeix.Masculi)
    {
        Mort();
        altrepeix.Mort();
    }
}
    public void Mort()
    {
        Viu = false;
    }
    public bool EstaViu()
    {
        return Viu;
    }
public void CanviaDireccio()
{
    var r = rnd.Next(4);
    D = (Direccio)r;
}
}
