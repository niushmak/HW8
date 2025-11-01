namespace adapter.processors
{
    public class stripepaymentservice
    {
        public void maketransaction(double totalamount)
        {
            Console.WriteLine("stripe processed $" + totalamount);
        }
    }
}