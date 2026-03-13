namespace Tasca;

public class Tauro : BasePeix
{
    private int vida = 75;
    
    public Tauro(int x,int y,bool masculi,Direccio d)
        : base(x,y,masculi,d)
    {
    }
    public override void Mou(int XMax, int YMax)
    {
        if(!EstaViu()) return;

        base.Mou(XMax,YMax);

        vida--;

        if(vida <= 0)
        {
            Mort();
        }
    }
    public override void Menja(BasePeix altrepeix)
    {
        if(!EstaViu() || !altrepeix.EstaViu())
            return;

        if(altrepeix is Tortuga)
        {
            CanviaDireccio();
            return;
        }
        if(altrepeix is Tauro)
        {
            base.Menja(altrepeix);
            return;
        }


        altrepeix.Mort();
    }
}