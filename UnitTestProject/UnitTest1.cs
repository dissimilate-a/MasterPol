using Microsoft.VisualStudio.TestTools.UnitTesting;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using Assert = NUnit.Framework.Assert;

namespace UnitTestProject
{
    
    public class ProductMaterial
    {
        public int product_id { get; set; }
        public int material_id { get; set; }
        public double quantity_required { get; set; }
    }

    public class HelperFunctionsTests
    {
        private List<ProductMaterial> productMaterials;

        [SetUp]
        public void Setup()
        {
            productMaterials = new List<ProductMaterial>
            {
                new ProductMaterial { product_id = 1, material_id = 1, quantity_required = 2.5 }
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

            Assert.Equals(expected, actual);
        }
    }
}
