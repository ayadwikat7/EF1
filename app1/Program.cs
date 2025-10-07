using app1.Data;
using app1.Models;

namespace app1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            applicationDbContextcs app=new applicationDbContextcs();
            var data= new Categories() { CategoryName="Electronics"};
            var data2 = new Categories() { CategoryName = "Electronics" };
            app.categories.Add(data);
            app.categories.Add(data2);
            var data3= new products() { ProductName = "Mobile", ProductDescription = "Smartphone", price = 20000, rate = 4 };
            app.products.Add(data3);
            app.SaveChanges();
        }
    }
}
