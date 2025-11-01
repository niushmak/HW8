using decorator.base;

namespace decorator.decorators
{
    public class whippedcream : beveragedecorator
    {
        public whippedcream(beverage b) : base(b) { }

        public override string getname()
        {
            return inner.getname() + " + whipped cream";
        }

        public override double cost()
        {
            return inner.cost() + 0.6;
        }
    }
}