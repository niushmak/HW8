using adapter.interfaces;

namespace adapter.processors
{
    public class paypalpaymentprocessor : ipaymentprocessor
    {
        public void processpayment(double amount)
        {
            Console.WriteLine("paypal charged $" + amount);
        }
    }
}