using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using Xunit;

namespace KeelteKoolV2.SeleniumTesting
{
    [TestCaseOrderer("KeelteKoolV2.SeleniumTesting.PriorityOrderer", "KeelteKoolV2.SeleniumTesting")]
    public class StudentFrontendTests
    {
        private const string BaseUrl = "https://localhost:7191/"; //rakenduse aadress, rakendus peab testide ajal töötama
        private const string TestLastName = "AAA_Selenium"; //"AAA" selleks, et kirje jääks nimekirja algusesse (Index näitab 20 esimest)
        private const string UpdatedLastName = "AAA_SeleniumUuendatud";
        private const string UpdatedFirstNamePrefix = "Uuendatud-";

        public static string thisRunGuid { get; set; } = string.Empty; //esimese testiga loodud õpilase unikaalne eesnimi
        public static string updatedFirstName { get; set; } = string.Empty; //uuendamise järel kasutatav eesnimi

        /// <summary>
        /// Testib uue õpilase loomist kasutajaliidese kaudu
        /// ja kontrollib, et loodud õpilane kuvatakse nimekirjas.
        /// </summary>
        [Fact]
        [Order(1)]
        public void Should_NavigateToIndex_AddStudentWithUniqueData_ReturnToIndex()
        {
            /* Ülesseade */
            IWebDriver driver = TestSetup_NavigateToIndex();
            try
            {
                /* tegevus */
                driver.FindElement(By.Id("IndexCreateNewStudent_BTN")).Click(); //click on create button
                thisRunGuid = Guid.NewGuid().ToString(); //unikaalne eesnimi, mille järgi järgmised testid kirje üles leiavad
                DataEntry_Student(driver, thisRunGuid, TestLastName); //enter data in view
                driver.FindElement(By.Id("CU_Create_BTN")).Click(); //click create button in create view

                /* kontroll */

                //kogume andmed
                IWebElement? row = FindRowByFirstName(driver, thisRunGuid);
                string firstName = row?.FindElement(By.Id("IndexTableStudentFirstName")).Text ?? "";
                string lastName = row?.FindElement(By.Id("IndexTableStudentLastName")).Text ?? "";

                //assertime
                Assert.NotNull(row);
                Assert.Equal(thisRunGuid, firstName);
                Assert.Equal(TestLastName, lastName);
                Assert.DoesNotContain("/Create", driver.Url); //kontrollime et pärast loomist ei jäädud loomise lehele
            }
            finally
            {
                driver.Quit(); //sulgeme akna ka siis, kui assert ebaõnnestub
            }
        }

        /// <summary>
        /// Testib õpilase vaatamist ja kontrollib, et detailvaates
        /// kuvatakse sama õpilase id, eesnimi, perekonnanimi ja ajatemplid.
        /// </summary>
        [Fact]
        [Order(2)]
        public void Should_NavigateToDetailsOfStudent_WithPreviouslyUniqueData()
        {
            /* ülesseade */
            IWebDriver driver = TestSetup_NavigateToIndex();
            try
            {
                /* tegevus */
                IWebElement? row = FindRowByFirstName(driver, thisRunGuid); //otsime eelmise testiga loodud õpilase
                Assert.NotNull(row);
                row!.FindElement(By.Id("IndexTableStudentDetails_BTN")).Click();

                //find data
                string id = driver.FindElement(By.Id("DD_StudentGuid")).Text;
                string firstName = driver.FindElement(By.Id("DD_StudentFirstName")).Text; //omab testimise jaoks vajalikku id-d
                string lastName = driver.FindElement(By.Id("DD_StudentLastName")).Text;
                string createdAt = driver.FindElement(By.Id("DD_StudentCreatedAt")).Text;
                string modifiedAt = driver.FindElement(By.Id("DD_StudentModifiedAt")).Text;

                /* Kontroll */
                Assert.True(Guid.TryParse(id, out _)); //kontrollime et id on korrektne Guid
                Assert.Equal(thisRunGuid, firstName);
                Assert.Equal(TestLastName, lastName);
                Assert.NotEmpty(createdAt);
                Assert.NotEmpty(modifiedAt);
                Assert.Contains("/Students/Details", driver.Url);
            }
            finally
            {
                driver.Quit();
            }
        }

        /// <summary>
        /// Testib olemasoleva õpilase andmete muutmist ja kontrollib,
        /// et nimekirjas kuvatakse uuendatud andmed ning vanad andmed on kadunud.
        /// </summary>
        [Fact]
        [Order(3)]
        public void Should_UpdateStudent_WithNewData()
        {
            /* Ülesseade */
            IWebDriver driver = TestSetup_NavigateToIndex();
            try
            {
                /* tegevus */
                IWebElement? row = FindRowByFirstName(driver, thisRunGuid);
                Assert.NotNull(row);
                row!.FindElement(By.Id("IndexTableStudentUpdate_BTN")).Click(); //click on edit link

                updatedFirstName = UpdatedFirstNamePrefix + thisRunGuid;
                DataClear_Student(driver); //puhastame vormi eelmised andmed
                DataEntry_Student(driver, updatedFirstName, UpdatedLastName); //sisestame uued andmed
                driver.FindElement(By.Id("CU_Update_BTN")).Click(); //click save button in update view

                /* kontroll */

                //kogume andmed
                IWebElement? updatedRow = FindRowByFirstName(driver, updatedFirstName);
                IWebElement? oldRow = FindRowByFirstName(driver, thisRunGuid);

                //assertime
                Assert.NotNull(updatedRow);
                Assert.Null(oldRow); //vana eesnimega kirjet enam ei ole
                Assert.Equal(UpdatedLastName, updatedRow!.FindElement(By.Id("IndexTableStudentLastName")).Text);
                Assert.DoesNotContain("/Update", driver.Url); //kontrollime et pärast salvestamist ei jäädud muutmise lehele
            }
            finally
            {
                driver.Quit();
            }
        }

        /// <summary>
        /// Testib õpilase kustutamist kustutamisvaate kaudu
        /// ja kontrollib, et õpilast enam nimekirjas ei ole.
        /// </summary>
        [Fact]
        [Order(100)]
        public void Should_DeleteStudent_FromDeleteView()
        {
            /* ülesseade */
            IWebDriver driver = TestSetup_NavigateToIndex();
            try
            {
                /* tegevus */
                IWebElement? row = FindRowByFirstName(driver, updatedFirstName); //otsime uuendatud õpilase
                Assert.NotNull(row);
                row!.FindElement(By.Id("IndexTableStudentDelete_BTN")).Click();

                Assert.Equal(updatedFirstName, driver.FindElement(By.Id("DEL_StudentFirstName")).Text); //kustutamisvaates on õige õpilane
                driver.FindElement(By.Id("DeleteDelete_BTN")).Click(); //click delete button in delete view

                /* kontroll */
                Assert.Null(FindRowByFirstName(driver, updatedFirstName)); //kontrollime et õpilast enam ei ole
                Assert.DoesNotContain("/Delete", driver.Url); //kontrollime et pärast kustutamist suunati tagasi nimekirja
            }
            finally
            {
                driver.Quit();
            }
        }

        /// <summary>
        /// Kontrollib, et õpilast ei saa luua tühjade väljadega:
        /// jäädakse loomise lehele ja nimekirja ei lisandu uut kirjet.
        /// </summary>
        [Fact]
        [Order(10)]
        public void Should_StayOnCreateView_WhenCreatingStudentWithEmptyFields()
        {
            /* Ülesseade */
            IWebDriver driver = TestSetup_NavigateToIndex();
            try
            {
                int rowsBefore = GetStudentRows(driver).Count; //ridade arv enne testi

                /* tegevus */
                driver.FindElement(By.Id("IndexCreateNewStudent_BTN")).Click();
                driver.FindElement(By.Id("CU_Create_BTN")).Click(); //proovime luua ilma andmeid sisestamata

                /* kontroll */
                Assert.Contains("/Students/Create", driver.Url); //kontrollime et jäädi loomise lehele
                Assert.Equal("", driver.FindElement(By.Id("CU_Student_FirstName")).GetAttribute("value"));

                driver.FindElement(By.Id("CU_Cancel_BTN")).Click();
                Assert.Equal(rowsBefore, GetStudentRows(driver).Count); //kontrollime et uut kirjet ei lisandunud
            }
            finally
            {
                driver.Quit();
            }
        }

        /// <summary>
        /// Kontrollib, et kustutamise tühistamine (Cancel)
        /// ei kustuta õpilast ja suunab tagasi nimekirja.
        /// </summary>
        [Fact]
        [Order(11)]
        public void Should_NotDeleteStudent_WhenDeleteIsCancelled()
        {
            /* Ülesseade */
            IWebDriver driver = TestSetup_NavigateToIndex();
            string name = Guid.NewGuid().ToString();
            try
            {
                CreateStudent(driver, name, TestLastName); //test loob endale ise kirje, et olla teistest testidest sõltumatu

                /* tegevus */
                FindRowByFirstName(driver, name)!.FindElement(By.Id("IndexTableStudentDelete_BTN")).Click();
                driver.FindElement(By.Id("DeleteCancel_BTN")).Click(); //click cancel button in delete view

                /* kontroll */
                Assert.DoesNotContain("/Delete", driver.Url); //kontrollime et suunati tagasi nimekirja
                Assert.NotNull(FindRowByFirstName(driver, name)); //kontrollime et õpilane on pärast tühistamist alles
            }
            finally
            {
                DeleteStudentIfExists(driver, name); //koristame pärast testi
                driver.Quit();
            }
        }

        /// <summary>
        /// Kontrollib, et detailvaate nupp "Back to list"
        /// viib tagasi õpilaste nimekirja.
        /// </summary>
        [Fact]
        [Order(12)]
        public void Should_ReturnToIndex_FromDetailsBackButton()
        {
            /* Ülesseade */
            IWebDriver driver = TestSetup_NavigateToIndex();
            string name = Guid.NewGuid().ToString();
            try
            {
                CreateStudent(driver, name, TestLastName);

                /* tegevus */
                FindRowByFirstName(driver, name)!.FindElement(By.Id("IndexTableStudentDetails_BTN")).Click();
                driver.FindElement(By.Id("DetailsBack_BTN")).Click(); //click back button in details view

                /* kontroll */
                Assert.EndsWith("/Students", driver.Url.TrimEnd('/'));
                Assert.NotNull(driver.FindElement(By.Id("IndexTable"))); //nimekirja tabel on nähtaval
                Assert.NotNull(FindRowByFirstName(driver, name));
            }
            finally
            {
                DeleteStudentIfExists(driver, name);
                driver.Quit();
            }
        }

        /// <summary>
        /// Kontrollib, et muutmise tühistamine (Cancel)
        /// ei salvesta vormis tehtud muudatusi.
        /// </summary>
        [Fact]
        [Order(13)]
        public void Should_NotSaveChanges_WhenUpdateIsCancelled()
        {
            /* Ülesseade */
            IWebDriver driver = TestSetup_NavigateToIndex();
            string name = Guid.NewGuid().ToString();
            try
            {
                CreateStudent(driver, name, TestLastName);

                /* tegevus */
                FindRowByFirstName(driver, name)!.FindElement(By.Id("IndexTableStudentUpdate_BTN")).Click();
                IWebElement lastNameInput = driver.FindElement(By.Id("CU_Student_LastName"));
                lastNameInput.Clear();
                lastNameInput.SendKeys("EiSalvestata"); //muudame välja, kuid ei salvesta
                driver.FindElement(By.Id("CU_Cancel_BTN")).Click(); //click cancel button in update view

                /* kontroll */
                IWebElement? row = FindRowByFirstName(driver, name);
                Assert.NotNull(row);
                Assert.Equal(TestLastName, row!.FindElement(By.Id("IndexTableStudentLastName")).Text); //kontrollime et andmed ei muutunud
            }
            finally
            {
                DeleteStudentIfExists(driver, name);
                driver.Quit();
            }
        }

        /// <summary>
        /// Kontrollib, et õpilase muutmise vorm on eeltäidetud
        /// õpilase praeguste andmetega.
        /// </summary>
        [Fact]
        [Order(14)]
        public void Should_PrefillUpdateForm_WithCurrentStudentData()
        {
            /* Ülesseade */
            IWebDriver driver = TestSetup_NavigateToIndex();
            string name = Guid.NewGuid().ToString();
            try
            {
                CreateStudent(driver, name, TestLastName);

                /* tegevus */
                FindRowByFirstName(driver, name)!.FindElement(By.Id("IndexTableStudentUpdate_BTN")).Click();

                /* kontroll */
                Assert.Contains("/Students/Update", driver.Url); //kontrollime et avati muutmise leht
                Assert.Equal(name, driver.FindElement(By.Id("CU_Student_FirstName")).GetAttribute("value"));
                Assert.Equal(TestLastName, driver.FindElement(By.Id("CU_Student_LastName")).GetAttribute("value"));
                Assert.NotNull(driver.FindElement(By.Id("CU_Update_BTN")));
            }
            finally
            {
                driver.Navigate().GoToUrl(BaseUrl + "Students"); //naaseme nimekirja, et kirje koristada
                DeleteStudentIfExists(driver, name);
                driver.Quit();
            }
        }

        /// <summary>
        /// Kontrollib, et navigatsioonimenüü link "Õpilased"
        /// avab õpilaste nimekirja.
        /// </summary>
        [Fact]
        [Order(15)]
        public void Should_OpenStudentsIndex_FromNavigationMenu()
        {
            /* Ülesseade */
            IWebDriver driver = new FirefoxDriver(); //brauserit juhtiv ja seal tegutsev draiver
            try
            {
                /* tegevus */
                driver.Url = BaseUrl; //navigeeritav aadress
                driver.FindElement(By.LinkText("Õpilased")).Click(); //simuleeritud tegevus elemendiga, antud juhul klikk

                /* kontroll */
                Assert.Contains("/Students", driver.Url);
                Assert.Equal("Students", driver.FindElement(By.TagName("h1")).Text);
                Assert.NotNull(driver.FindElement(By.Id("IndexCreateNewStudent_BTN")));
            }
            finally
            {
                driver.Quit();
            }
        }

        //eof

        /// <summary>
        /// Ülesseade meetod mis tekitab draiveri, navigeerib aadressile ja vajutab Õpilaste lingile.
        /// </summary>
        /// <returns>Tagastab testisiseselt kasutatava draiveri</returns>
        private static IWebDriver TestSetup_NavigateToIndex()
        {
            IWebDriver driver = new FirefoxDriver(); //brauserit juhtiv ja seal tegutsev draiver
            driver.Url = BaseUrl; //navigeeritav aadress
            driver.FindElement(By.LinkText("Õpilased")).Click(); //otsime testitava osa lingi ja vajutame sellele
            return driver;
        }

        /// <summary>
        /// Tagastab õpilaste nimekirja tabeli kõik andmeread (ilma päiseta).
        /// </summary>
        /// <param name="driver">Hetkel käsitletav draiver</param>
        private static List<IWebElement> GetStudentRows(IWebDriver driver)
        {
            return driver.FindElement(By.Id("IndexTable"))
                .FindElement(By.TagName("tbody"))
                .FindElements(By.TagName("tr"))
                .ToList();
        }

        /// <summary>
        /// Otsib nimekirjast õpilase rea eesnime järgi.
        /// </summary>
        /// <param name="driver">Hetkel käsitletav draiver</param>
        /// <param name="firstName">Otsitav eesnimi (testides hoitakse selles unikaalset Guidi)</param>
        /// <returns>Tagastab tabeli rea või null, kui sellist rida ei leita</returns>
        private static IWebElement? FindRowByFirstName(IWebDriver driver, string firstName)
        {
            return GetStudentRows(driver)
                .FirstOrDefault(r => r.FindElement(By.Id("IndexTableStudentFirstName")).Text == firstName);
        }

        /// <summary>
        /// Sisestab loomise või muutmise vormi eesnime ja perekonnanime.
        /// </summary>
        /// <param name="driver">WebDriver mida hetkel test rakendab</param>
        /// <param name="firstName">Sisestatav eesnimi</param>
        /// <param name="lastName">Sisestatav perekonnanimi</param>
        private static void DataEntry_Student(IWebDriver driver, string firstName, string lastName)
        {
            driver.FindElement(By.Id("CU_Student_FirstName")).SendKeys(firstName);
            driver.FindElement(By.Id("CU_Student_LastName")).SendKeys(lastName);
        }

        /// <summary>
        /// Puhastab andmeväljad meetodile kaasaantud draiveri sessioonis
        /// </summary>
        /// <param name="driver">Hetkel käsitletav draiver</param>
        private static void DataClear_Student(IWebDriver driver)
        {
            driver.FindElement(By.Id("CU_Student_FirstName")).Clear();
            driver.FindElement(By.Id("CU_Student_LastName")).Clear();
        }

        /// <summary>
        /// Loob õpilase (eeldab, et draiver on nimekirja lehel) ja jääb nimekirja lehele.
        /// </summary>
        /// <param name="driver">Hetkel käsitletav draiver</param>
        /// <param name="firstName">Loodava õpilase eesnimi</param>
        /// <param name="lastName">Loodava õpilase perekonnanimi</param>
        private static void CreateStudent(IWebDriver driver, string firstName, string lastName)
        {
            driver.FindElement(By.Id("IndexCreateNewStudent_BTN")).Click();
            DataEntry_Student(driver, firstName, lastName);
            driver.FindElement(By.Id("CU_Create_BTN")).Click();
        }

        /// <summary>
        /// Koristusmeetod: kustutab õpilase, kui ta on veel olemas (eeldab nimekirja lehte
        /// või navigeerib sinna). Koristus ei tohi testi tulemust rikkuda, seega vead neelatakse.
        /// </summary>
        /// <param name="driver">Hetkel käsitletav draiver</param>
        /// <param name="firstName">Kustutatava õpilase eesnimi</param>
        private static void DeleteStudentIfExists(IWebDriver driver, string firstName)
        {
            try
            {
                if (!driver.Url.TrimEnd('/').EndsWith("/Students"))
                {
                    driver.Navigate().GoToUrl(BaseUrl + "Students");
                }
                FindRowByFirstName(driver, firstName)?.FindElement(By.Id("IndexTableStudentDelete_BTN")).Click();
                driver.FindElement(By.Id("DeleteDelete_BTN")).Click();
            }
            catch (WebDriverException)
            {
                //koristus ei tohi testi tulemust rikkuda
            }
        }
    }
}
