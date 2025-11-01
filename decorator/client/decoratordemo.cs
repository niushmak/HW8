using decorator.base;
using decorator.beverages;
using decorator.decorators;

namespace decorator.client
{
    public class decoratordemo
    {
        public static void run()
        {
            beverage cup = new latte();
            cup = new milk(cup);
            cup = new sugar(cup);
            cup = new whippedcream(cup);

            Console.WriteLine("order: " + cup.getname());
            Console.WriteLine("total: $" + cup.cost());

            Console.WriteLine();

            beverage mug = new tea();
            mug = new caramel(mug);
            mug = new milk(mug);

            Console.WriteLine("order: " + mug.getname());
            Console.WriteLine("total: $" + mug.cost());
        }
    }
}