using IFSPStore.Domain.Entities;
using IFSPStore.Repository.Context;
using System.Diagnostics;
using System.Text.Json;

namespace IFSPStore.Text
{
    [TestClass]
    public sealed class RepositoryTest
    {
        [TestMethod]
        public void TestCategory()
        {
            using (var context = new IFSPStoreContext())
            {
                Console.WriteLine($"Criado");

                var category1 = new Category(1, "Carnes");
                var category2 = new Category(2, "Bebidas");
                var category3 = new Category(3, "Higiene");

                context.Categories.Add(category1);
                context.Categories.Add(category2);
                context.Categories.Add(category3);
                context.SaveChanges();
                Console.WriteLine($"Salvo");
            }
            using (var context = new IFSPStoreContext())
            {
                foreach (var cat in context.Categories)
                {
                    Console.WriteLine(JsonSerializer.Serialize(cat));
                }
                Console.WriteLine($"List done!");
            }
        }
    }
}
