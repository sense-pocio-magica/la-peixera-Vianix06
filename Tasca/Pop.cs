namespace Tasca;

public class Pop : BasePeix
{
    public Pop(int x,int y,Direccio d)
        : base(x,y,null,d)
    {
    }

    public override void Mou(int XMax,int YMax)
    {
        if(!EstaViu()) return;

        switch(D)
        {
            case Direccio.dreta:
                if(X < XMax) X++;
                else CanviaDireccio();
                break;

            case Direccio.esquerra:
                if(X > 0) X--;
                else CanviaDireccio();
                break;

            case Direccio.adalt:
                if(Y < YMax) Y++;
                else CanviaDireccio();
                break;

            case Direccio.abaix:
                if(Y > 0) Y--;
                else CanviaDireccio();
                break;
        }


        if(X != 0 && X != XMax && Y != 0 && Y != YMax)
        {
            if(X < XMax/2) X = 0;
            else X = XMax;
        }
    }

    public override void Menja(BasePeix altrepeix)
    {
        if(!EstaViu() || !altrepeix.EstaViu())
            return;


        if(Masculi == altrepeix.Masculi)
        {
            CanviaDireccio();
        }
    }
}