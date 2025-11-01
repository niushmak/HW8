namespace decorator.base
{
    public abstract class beveragedecorator : beverage
    {
        protected beverage inner;

        public beveragedecorator(beverage b)
        {
            inner = b;
        }

        public override string getname()
        {
            return inner.getname();
        }

        public override double cost()
        {
            return inner.cost();
        }
    }
}