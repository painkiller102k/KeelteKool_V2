using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using Xunit;

namespace KeelteKoolV2.SeleniumTesting
{
    [TestCaseOrderer("KeelteKoolV2.SeleniumTesting.PriorityOrderer", "KeelteKoolV2.SeleniumTesting")]
    public class StudentFrontendTests
    {
        private const string BaseUrl = "https://localhost:7191/";
        private const string TestLastName = "AAA_Selenium";
        private const string UpdatedLastName = "AAA_SeleniumUuendatud";
        private const string UpdatedFirstNamePrefix = "Uuendatud-";

        public static string thisRunGuid { get; set; } = string.Empty;
        public static string updatedFirstName { get; set; } = string.Empty;

        [Fact]
        [Order(1)]
        public void Should_NavigateToIndex_AddStudentWithUniqueData_ReturnToIndex()
        {
            IWebDriver driver = TestSetup_NavigateToIndex();
            try
            {
                driver.FindElement(By.Id("IndexCreateNewStudent_BTN")).Click();
                thisRunGuid = Guid.NewGuid().ToString();
                DataEntry_Student(driver, thisRunGuid, TestLastName);
                driver.FindElement(By.Id("CU_Create_BTN")).Click();

                IWebElement? row = FindRowByFirstName(driver, thisRunGuid);
                string firstName = row?.FindElement(By.Id("IndexTableStudentFirstName")).Text ?? "";
                string lastName = row?.FindElement(By.Id("IndexTableStudentLastName")).Text ?? "";

                Assert.NotNull(row);
                Assert.Equal(thisRunGuid, firstName);
                Assert.Equal(TestLastName, lastName);
                Assert.DoesNotContain("/Create", driver.Url);
            }
            finally
            {
                driver.Quit();
            }
        }

        [Fact]
        [Order(2)]
        public void Should_NavigateToDetailsOfStudent_WithPreviouslyUniqueData()
        {
            IWebDriver driver = TestSetup_NavigateToIndex();
            try
            {
                IWebElement? row = FindRowByFirstName(driver, thisRunGuid);
                Assert.NotNull(row);
                row!.FindElement(By.Id("IndexTableStudentDetails_BTN")).Click();

                string id = driver.FindElement(By.Id("DD_StudentGuid")).Text;
                string firstName = driver.FindElement(By.Id("DD_StudentFirstName")).Text;
                string lastName = driver.FindElement(By.Id("DD_StudentLastName")).Text;
                string createdAt = driver.FindElement(By.Id("DD_StudentCreatedAt")).Text;
                string modifiedAt = driver.FindElement(By.Id("DD_StudentModifiedAt")).Text;

                Assert.True(Guid.TryParse(id, out _));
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

        [Fact]
        [Order(3)]
        public void Should_UpdateStudent_WithNewData()
        {
            IWebDriver driver = TestSetup_NavigateToIndex();
            try
            {
                IWebElement? row = FindRowByFirstName(driver, thisRunGuid);
                Assert.NotNull(row);
                row!.FindElement(By.Id("IndexTableStudentUpdate_BTN")).Click();

                updatedFirstName = UpdatedFirstNamePrefix + thisRunGuid;
                DataClear_Student(driver);
                DataEntry_Student(driver, updatedFirstName, UpdatedLastName);
                driver.FindElement(By.Id("CU_Update_BTN")).Click();

                IWebElement? updatedRow = FindRowByFirstName(driver, updatedFirstName);
                IWebElement? oldRow = FindRowByFirstName(driver, thisRunGuid);

                Assert.NotNull(updatedRow);
                Assert.Null(oldRow);
                Assert.Equal(UpdatedLastName, updatedRow!.FindElement(By.Id("IndexTableStudentLastName")).Text);
                Assert.DoesNotContain("/Update", driver.Url);
            }
            finally
            {
                driver.Quit();
            }
        }

        [Fact]
        [Order(100)]
        public void Should_DeleteStudent_FromDeleteView()
        {
            IWebDriver driver = TestSetup_NavigateToIndex();
            try
            {
                IWebElement? row = FindRowByFirstName(driver, updatedFirstName);
                Assert.NotNull(row);
                row!.FindElement(By.Id("IndexTableStudentDelete_BTN")).Click();

                Assert.Equal(updatedFirstName, driver.FindElement(By.Id("DEL_StudentFirstName")).Text);
                driver.FindElement(By.Id("DeleteDelete_BTN")).Click();

                Assert.Null(FindRowByFirstName(driver, updatedFirstName));
                Assert.DoesNotContain("/Delete", driver.Url);
            }
            finally
            {
                driver.Quit();
            }
        }

        [Fact]
        [Order(10)]
        public void Should_StayOnCreateView_WhenCreatingStudentWithEmptyFields()
        {
            IWebDriver driver = TestSetup_NavigateToIndex();
            try
            {
                int rowsBefore = GetStudentRows(driver).Count;
                driver.FindElement(By.Id("IndexCreateNewStudent_BTN")).Click();
                driver.FindElement(By.Id("CU_Create_BTN")).Click();

                Assert.Contains("/Students/Create", driver.Url);
                Assert.Equal("", driver.FindElement(By.Id("CU_Student_FirstName")).GetAttribute("value"));

                driver.FindElement(By.Id("CU_Cancel_BTN")).Click();
                Assert.Equal(rowsBefore, GetStudentRows(driver).Count);
            }
            finally
            {
                driver.Quit();
            }
        }

        [Fact]
        [Order(11)]
        public void Should_NotDeleteStudent_WhenDeleteIsCancelled()
        {
            IWebDriver driver = TestSetup_NavigateToIndex();
            string name = Guid.NewGuid().ToString();
            try
            {
                CreateStudent(driver, name, TestLastName);

                FindRowByFirstName(driver, name)!.FindElement(By.Id("IndexTableStudentDelete_BTN")).Click();
                driver.FindElement(By.Id("DeleteCancel_BTN")).Click();

                Assert.DoesNotContain("/Delete", driver.Url);
                Assert.NotNull(FindRowByFirstName(driver, name));
            }
            finally
            {
                DeleteStudentIfExists(driver, name);
                driver.Quit();
            }
        }

        [Fact]
        [Order(12)]
        public void Should_ReturnToIndex_FromDetailsBackButton()
        {
            IWebDriver driver = TestSetup_NavigateToIndex();
            string name = Guid.NewGuid().ToString();
            try
            {
                CreateStudent(driver, name, TestLastName);
                FindRowByFirstName(driver, name)!.FindElement(By.Id("IndexTableStudentDetails_BTN")).Click();
                driver.FindElement(By.Id("DetailsBack_BTN")).Click();

                Assert.EndsWith("/Students", driver.Url.TrimEnd('/'));
                Assert.NotNull(driver.FindElement(By.Id("IndexTable")));
                Assert.NotNull(FindRowByFirstName(driver, name));
            }
            finally
            {
                DeleteStudentIfExists(driver, name);
                driver.Quit();
            }
        }

        [Fact]
        [Order(13)]
        public void Should_NotSaveChanges_WhenUpdateIsCancelled()
        {
            IWebDriver driver = TestSetup_NavigateToIndex();
            string name = Guid.NewGuid().ToString();
            try
            {
                CreateStudent(driver, name, TestLastName);

                FindRowByFirstName(driver, name)!.FindElement(By.Id("IndexTableStudentUpdate_BTN")).Click();
                IWebElement lastNameInput = driver.FindElement(By.Id("CU_Student_LastName"));
                lastNameInput.Clear();
                lastNameInput.SendKeys("EiSalvestata");
                driver.FindElement(By.Id("CU_Cancel_BTN")).Click();

                IWebElement? row = FindRowByFirstName(driver, name);
                Assert.NotNull(row);
                Assert.Equal(TestLastName, row!.FindElement(By.Id("IndexTableStudentLastName")).Text);
            }
            finally
            {
                DeleteStudentIfExists(driver, name);
                driver.Quit();
            }
        }

        [Fact]
        [Order(14)]
        public void Should_PrefillUpdateForm_WithCurrentStudentData()
        {
            IWebDriver driver = TestSetup_NavigateToIndex();
            string name = Guid.NewGuid().ToString();
            try
            {
                CreateStudent(driver, name, TestLastName);
                FindRowByFirstName(driver, name)!.FindElement(By.Id("IndexTableStudentUpdate_BTN")).Click();

                Assert.Contains("/Students/Update", driver.Url);
                Assert.Equal(name, driver.FindElement(By.Id("CU_Student_FirstName")).GetAttribute("value"));
                Assert.Equal(TestLastName, driver.FindElement(By.Id("CU_Student_LastName")).GetAttribute("value"));
                Assert.NotNull(driver.FindElement(By.Id("CU_Update_BTN")));
            }
            finally
            {
                driver.Navigate().GoToUrl(BaseUrl + "Students");
                DeleteStudentIfExists(driver, name);
                driver.Quit();
            }
        }

        [Fact]
        [Order(15)]
        public void Should_OpenStudentsIndex_FromNavigationMenu()
        {
            IWebDriver driver = new FirefoxDriver();
            try
            {
                driver.Url = BaseUrl;
                driver.FindElement(By.LinkText("Õpilased")).Click();

                Assert.Contains("/Students", driver.Url);
                Assert.Equal("Students", driver.FindElement(By.TagName("h1")).Text);
                Assert.NotNull(driver.FindElement(By.Id("IndexCreateNewStudent_BTN")));
            }
            finally
            {
                driver.Quit();
            }
        }

        private static IWebDriver TestSetup_NavigateToIndex()
        {
            IWebDriver driver = new FirefoxDriver();
            driver.Url = BaseUrl;
            driver.FindElement(By.LinkText("Õpilased")).Click();
            return driver;
        }

        private static List<IWebElement> GetStudentRows(IWebDriver driver)
        {
            return driver.FindElement(By.Id("IndexTable"))
                .FindElement(By.TagName("tbody"))
                .FindElements(By.TagName("tr"))
                .ToList();
        }

        private static IWebElement? FindRowByFirstName(IWebDriver driver, string firstName)
        {
            return GetStudentRows(driver)
                .FirstOrDefault(r => r.FindElement(By.Id("IndexTableStudentFirstName")).Text == firstName);
        }

        private static void DataEntry_Student(IWebDriver driver, string firstName, string lastName)
        {
            driver.FindElement(By.Id("CU_Student_FirstName")).SendKeys(firstName);
            driver.FindElement(By.Id("CU_Student_LastName")).SendKeys(lastName);
        }

        private static void DataClear_Student(IWebDriver driver)
        {
            driver.FindElement(By.Id("CU_Student_FirstName")).Clear();
            driver.FindElement(By.Id("CU_Student_LastName")).Clear();
        }

        private static void CreateStudent(IWebDriver driver, string firstName, string lastName)
        {
            driver.FindElement(By.Id("IndexCreateNewStudent_BTN")).Click();
            DataEntry_Student(driver, firstName, lastName);
            driver.FindElement(By.Id("CU_Create_BTN")).Click();
        }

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
            }
        }
    }
}
