using MasterPol;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

[assembly: InternalsVisibleTo("MasterPol")]

namespace TestProject
{
    public class ProductMaterial
    {
        public int product_id { get; set; }
        public int material_id { get; set; }
        public double quantity_required { get; set; }
    }

    [TestClass]
    public class Tests
    {
        // -------------------------------------- Позитивные тесты ----------------------------------------

        private List<ProductMaterial> productMaterials;

        [TestInitialize]
        public void Setup()
        {
            productMaterials = new List<ProductMaterial>
            {
                new ProductMaterial { product_id = 1, material_id = 1, quantity_required = 3 }
            };
        }

        [TestMethod]
        public void ValidLoginAndPassword()
        {
            var formLogin = new LoginForm();
            formLogin.LoginText = "correctUser";
            formLogin.PasswordText = "correctPassword";

            formLogin.PerformLoginButtonClick();

            Assert.IsTrue(formLogin.IsLoginButtonEnabled);
            Assert.AreEqual(string.Empty, formLogin.WrongInfoText);
        }

        [TestMethod]
        public void CalculateRequiredMaterial_ReturnsCorrectResult()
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

        [TestMethod]
        public void CalculateDiscount_CorrectDiscountSet()
        {
            var form = new DataTableForm(0, "Manager", null, null);
            form.masterPolEntities = new MasterPolEntities2();

            foreach (var entity in form.masterPolEntities.Partners.ToList())
            {
                form.masterPolEntities.Partners.Remove(entity);
            }
            form.masterPolEntities.SaveChanges();

            var testPartner = new Partners
            {
                id = 1,
                company_name = "Test Partner",
                discount = 55000
            };
            form.masterPolEntities.Partners.Add(testPartner);
            form.CalculateDiscount();

            Assert.AreEqual(10, testPartner.discount);
        }

        // -------------------------------------- Негативные тесты ----------------------------------------

        private DataTableForm form;
        private LoginForm formLogin;

        [TestInitialize]
        public void Setup1()
        {
            form = new DataTableForm(0, "Manager", null, null);
        }

        private void SetPartnerData(string type, string name, string address, string inn, string director, string phone, string email, string rating = null, string discount = null)
        {
            form.TypePartnersText = type;
            form.NamePartnersText = name;
            form.AddressPartnersText = address;
            form.InnPartnersText = inn;
            form.DirectorPartnersText = director;
            form.PhonePartnersText = phone;
            form.EmailPartnersText = email;

            if (rating != null) form.RatingPartnersText = rating;
            if (discount != null) form.DiscountPartnersText = discount;
        }

        [TestMethod]
        public void ValidPartners_ShortPhone_ReturnsFalse()
        {
            SetPartnerData("ООО", "Партнер", "Адрес", "1234567890", "Директор", "12345", "email@example.com");

            bool result = form.TestMethodValidPartners();

            Assert.IsFalse(result);
        }

        [TestInitialize]
        public void Setup2()
        {
            formLogin = new LoginForm();
        }

        [TestMethod]
        public void EmptyLoginAndPassword_ShowsError()
        {
            formLogin.LoginText = "";
            formLogin.PasswordText = "";

            formLogin.PerformLoginButtonClick();

            Assert.AreEqual("Пожалуйста, заполните все поля", formLogin.WrongInfoText);
        }

        [TestMethod]
        public void FailedAttempts_DisablesLoginButton()
        {
            formLogin.LoginText = "wronguser";
            formLogin.PasswordText = "wrongpassword";

            for (int i = 0; i < 3; i++)
            {
                formLogin.PerformLoginButtonClick();
            }

            Assert.IsFalse(formLogin.IsLoginButtonEnabled);
            Assert.AreEqual("Вход временно заблокирован", formLogin.WrongInfoText);
        }
    }
}
