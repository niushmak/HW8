using decorator.base;

namespace decorator.beverages
{
    public class mocha : beverage
    {
        public override string getname()
        {
            return "mocha";
        }

        public override double cost()
        {
            return 3.5;
        }
    }
}