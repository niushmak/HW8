using adapter.interfaces;
using adapter.processors;

namespace adapter.adapters
{
    public class squarepaymentadapter : ipaymentprocessor
    {
        private readonly squarepaymentservice square;

        public squarepaymentadapter(squarepaymentservice s)
        {
            square = s;
        }

        public void processpayment(double amount)
        {
            square.pay(amount);
        }
    }
}