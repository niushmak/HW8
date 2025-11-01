using decorator.base;

namespace decorator.beverages
{
    public class tea : beverage
    {
        public override string getname()
        {
            return "tea";
        }

        public override double cost()
        {
            return 1.8;
        }
    }
}