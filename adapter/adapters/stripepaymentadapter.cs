using adapter.interfaces;
using adapter.processors;

namespace adapter.adapters
{
    public class stripepaymentadapter : ipaymentprocessor
    {
        private readonly stripepaymentservice stripe;

        public stripepaymentadapter(stripepaymentservice s)
        {
            stripe = s;
        }

        public void processpayment(double amount)
        {
            stripe.maketransaction(amount);
        }
    }
}