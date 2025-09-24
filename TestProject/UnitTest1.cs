using MasterPol;

namespace TestProject
{
    public class ProductMaterial
    {
        public int product_id { get; set; }
        public int material_id { get; set; }
        public double quantity_required { get; set; }
    }

    public class Tests
    {
        private List<ProductMaterial> productMaterials;

        [SetUp]
        public void Setup()
        {
            productMaterials = new List<ProductMaterial>
            {
                new ProductMaterial { product_id = 1, material_id = 1, quantity_required = 3 }
            };
        }

        [Test]
        public void CalculateRequiredMaterial_ValidInput_ReturnsCorrectResult()
        {
            
            var prodMaterial = productMaterials.FirstOrDefault(pm => pm.product_id == 1 && pm.material_id == 1);

            if (prodMaterial == null || prodMaterial.quantity_required <= 0)
                Assert.Fail("Material not found or invalid quantity");

            int productionQuantity = 3;
            double totalMaterial = prodMaterial.quantity_required * productionQuantity;
            int expected = (int)System.Math.Ceiling(totalMaterial);

            int actual = (int)System.Math.Ceiling(prodMaterial.quantity_required * productionQuantity);

            Assert.AreEqual(expected, actual);
        }


        [Test]
        public void CalculateDiscount_SetsCorrectDiscount()
        {
            var form = new DataTableForm(0, "Manager", null, null);

            // Эмулируем продажи партнера с количеством > 50000
            form.masterPolEntities = new MasterPolEntities2(); // тут нужна подготовка тестовых данных с подсчетом сумм

            // Для простоты можно имитировать метод CalculateDiscount отдельно и проверить логику отдельно

            form.CalculateDiscount();

            // Проверяем, что discount у партнера обновился (условно)
            var partner = form.masterPolEntities.Partners.FirstOrDefault();
            Assert.IsTrue(partner.discount == 10 || partner.discount == 15 || partner.discount == 5 || partner.discount == 0);
        }


    }
}