using decorator.base;

namespace decorator.decorators
{
    public class milk : beveragedecorator
    {
        public milk(beverage b) : base(b) { }

        public override string getname()
        {
            return inner.getname() + " + milk";
        }

        public override double cost()
        {
            return inner.cost() + 0.4;
        }
    }
}