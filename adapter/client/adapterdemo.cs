using adapter.interfaces;
using adapter.processors;
using adapter.adapters;

namespace adapter.client
{
    public class adapterdemo
    {
        public static void run()
        {
            ipaymentprocessor alpha = new paypalpaymentprocessor();
            ipaymentprocessor beta = new stripepaymentadapter(new stripepaymentservice());
            ipaymentprocessor gamma = new squarepaymentadapter(new squarepaymentservice());

            alpha.processpayment(19.99);
            beta.processpayment(42.50);
            gamma.processpayment(7.25);
        }
    }
}