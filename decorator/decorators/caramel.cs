using decorator.base;

namespace decorator.decorators
{
    public class caramel : beveragedecorator
    {
        public caramel(beverage b) : base(b) { }

        public override string getname()
        {
            return inner.getname() + " + caramel";
        }

        public override double cost()
        {
            return inner.cost() + 0.5;
        }
    }
}