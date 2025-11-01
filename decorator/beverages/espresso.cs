using decorator.base;

namespace decorator.beverages
{
    public class espresso : beverage
    {
        public override string getname()
        {
            return "espresso";
        }

        public override double cost()
        {
            return 2.5;
        }
    }
}