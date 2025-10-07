using IFSPStore.Repository.Context;
using System.Diagnostics;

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
            }
        }
    }
}
