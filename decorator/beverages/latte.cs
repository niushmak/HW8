using decorator.base;

namespace decorator.beverages
{
    public class latte : beverage
    {
        public override string getname()
        {
            return "latte";
        }

        public override double cost()
        {
            return 3.2;
        }
    }
}