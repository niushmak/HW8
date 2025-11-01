using decorator.base;

namespace decorator.decorators
{
    public class sugar : beveragedecorator
    {
        public sugar(beverage b) : base(b) { }

        public override string getname()
        {
            return inner.getname() + " + sugar";
        }

        public override double cost()
        {
            return inner.cost() + 0.2;
        }
    }
}