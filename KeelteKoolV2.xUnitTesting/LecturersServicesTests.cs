using KeelteKoolV2.Core.Domain;
using KeelteKoolV2.Core.DTO;
using KeelteKoolV2.Core.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace KeelteKoolV2.xUnitTesting
{
    public class LecturersServicesTests : TestBase
    {
        /// <summary>
        /// Test kontrollib, et uue õppejõu lisamisel tagastatakse õppejõud samade andmetega.
        /// </summary>
        [Fact]
        public async Task Should_AddNewLecturer_WhenResultIsReturned()
        {
            //ülesseade
            LecturerDTO newLecturerDTO = new LecturerDTO();
            newLecturerDTO.FirstName = "Mari";
            newLecturerDTO.LastName = "Maasikas";
            newLecturerDTO.Qualifications = "Magistrikraad";

            //tegevus
            var result = await Svc<ILecturersServices>().Create(newLecturerDTO);

            //kontroll
            Assert.NotNull(result); //kontrollime et teenus tagastas objekti
            Assert.NotEqual(Guid.Empty, result.Id); //kontrollime et objektile tehti uus id
            //kontrollime et teenus ei kaotanud ära andmeid mis me sisestasime
            Assert.Equal(newLecturerDTO.FirstName, result.FirstName);
            Assert.Equal(newLecturerDTO.LastName, result.LastName);
            Assert.Equal(newLecturerDTO.Qualifications, result.Qualifications);
        }

        /// <summary>
        /// Test kontrollib, et tühja eesnime või perekonnanimega õppejõudu ei lisata,
        /// aga täidetud nimedega õppejõud lisatakse.
        /// </summary>
        [Fact]
        public async Task ShouldNot_AddNewLecturer_WhenFieldsEmpty()
        {
            //ülesseade
            LecturerDTO bothEmpty = MockLecturerDTOData();
            bothEmpty.FirstName = string.Empty;
            bothEmpty.LastName = string.Empty;

            LecturerDTO firstNameEmpty = MockLecturerDTOData();
            firstNameEmpty.FirstName = string.Empty;

            LecturerDTO lastNameEmpty = MockLecturerDTOData();
            lastNameEmpty.LastName = string.Empty;

            LecturerDTO correctData = MockLecturerDTOData();

            //tegevus
            var result = await Svc<ILecturersServices>().Create(bothEmpty);
            var resultFirstNameEmpty = await Svc<ILecturersServices>().Create(firstNameEmpty);
            var resultLastNameEmpty = await Svc<ILecturersServices>().Create(lastNameEmpty);
            var resultCorrect = await Svc<ILecturersServices>().Create(correctData);

            //kontroll
            Assert.Null(result); //kontrollime et teenus lükkas objekti lisamise tagasi, kui mõlemad nimed on tühjad
            Assert.Null(resultFirstNameEmpty); //kontrollime et tühja eesnimega objekti ei lisata
            Assert.Null(resultLastNameEmpty); //kontrollime et tühja perekonnanimega objekti ei lisata
            Assert.NotNull(resultCorrect); //kontrollime et õigete andmetega objekt lisatakse
            Assert.Equal("Test", resultCorrect.FirstName); //kontrollime et lisati õiged andmed
        }

        /// <summary>
        /// Test kontrollib, et lisatud õppejõud leitakse tema id järgi üles.
        /// </summary>
        [Fact]
        public async Task Should_ReturnLecturerDetails_WhenGuidIsNotNull()
        {
            //ülesseade
            LecturerDTO lecturer = MockLecturerDTOData();
            var createdLecturer = await Svc<ILecturersServices>().Create(lecturer);

            //tegevus
            //kasutame loodud objekti id-d, et see objekt DetailAsync meetodiga tagasi lugeda
            var result = await Svc<ILecturersServices>().DetailAsync(createdLecturer.Id);

            //kontroll
            Assert.NotNull(result); //kontrollime et tagastati midagi
            Assert.Equal(createdLecturer.Id, result.Id); //kontrollime et id on sama
            Assert.Equal("Test", result.FirstName); //kontrollime et andmed on õiged
            Assert.Equal("Õppejõud", result.LastName);
            Assert.Equal("Bakalaureusekraad", result.Qualifications);
        }

        /// <summary>
        /// Test kontrollib, et õppejõu andmete muutmisel salvestatakse uued andmed.
        /// </summary>
        [Fact]
        public async Task Should_UpdateLecturerWithNewData_WhenDataIsDifferentFromDB()
        {
            //ülesseade
            LecturerDTO data = MockLecturerDTOData();
            var result = await Svc<ILecturersServices>().Create(data);

            var dto = new LecturerDTO();
            dto.Id = result.Id;
            dto.FirstName = "Jaan";
            dto.LastName = "Tamm";
            dto.Qualifications = "Doktorikraad";

            //tegevus
            var result2 = await Svc<ILecturersServices>().Update(dto);

            //kontroll
            Assert.NotNull(result2); //kontrollime et teenus tagastas objekti
            Assert.Equal(dto.Id, result2.Id); //kontrollime et muudeti sama objekti
            //kontrollime et uued andmed salvestati
            Assert.Equal(dto.FirstName, result2.FirstName);
            Assert.Equal(dto.LastName, result2.LastName);
            Assert.Equal(dto.Qualifications, result2.Qualifications);
        }

        /// <summary>
        /// Test kontrollib, et õige id korral õppejõud kustutatakse ja teda enam ei leita.
        /// </summary>
        [Fact]
        public async Task Should_DeleteDataFromDB_WhenValidIDIsGiven()
        {
            //ülesseade
            LecturerDTO lecturer = MockLecturerDTOData();
            var createdLecturer = await Svc<ILecturersServices>().Create(lecturer);

            //tegevus
            var deletedLecturer = await Svc<ILecturersServices>().Delete(createdLecturer.Id);
            var result = await Svc<ILecturersServices>().DetailAsync(createdLecturer.Id);

            //kontroll
            Assert.Null(result); //kontrollime et kustutatud objekti enam ei leita
            Assert.NotNull(deletedLecturer); //kontrollime et teenus tagastas kustutatud objekti
            Assert.Equal(createdLecturer, deletedLecturer); //kontrollime et kustutati just see objekt
            Assert.Equal(createdLecturer.Id, deletedLecturer.Id);
            Assert.NotEqual(deletedLecturer, result);
        }

        // OMAD TESTID

        /// <summary>
        /// Test kontrollib, et olematu id järgi õppejõudu ei leita.
        /// </summary>
        [Fact]
        public async Task ShouldNot_ReturnLecturer_WhenIdDoesNotExist()
        {
            //ülesseade
            LecturerDTO lecturer = MockLecturerDTOData();
            var createdLecturer = await Svc<ILecturersServices>().Create(lecturer);
            Guid wrongId = Guid.NewGuid();

            //tegevus
            var result = await Svc<ILecturersServices>().DetailAsync(wrongId);
            var existingResult = await Svc<ILecturersServices>().DetailAsync(createdLecturer.Id);

            //kontroll
            Assert.Null(result); //kontrollime et olematu id-ga objekti ei leitud
            Assert.NotNull(existingResult); //kontrollime et olemasolev õppejõud leitakse endiselt
            Assert.Equal(createdLecturer.Id, existingResult.Id);
            Assert.NotEqual(wrongId, existingResult.Id); //kontrollime et leiti õige id-ga õppejõud
            Assert.Equal("Test", existingResult.FirstName);
        }

        /// <summary>
        /// Test kontrollib, et olematu id korral ei kustutata midagi ja olemasolev õppejõud jääb alles.
        /// </summary>
        [Fact]
        public async Task ShouldNot_DeleteLecturer_WhenIdDoesNotExist()
        {
            //ülesseade
            LecturerDTO lecturer = MockLecturerDTOData();
            var createdLecturer = await Svc<ILecturersServices>().Create(lecturer);

            //tegevus
            var deletedLecturer = await Svc<ILecturersServices>().Delete(Guid.NewGuid());
            var result = await Svc<ILecturersServices>().DetailAsync(createdLecturer.Id);

            //kontroll
            Assert.Null(deletedLecturer); //kontrollime et midagi ei kustutatud
            Assert.NotNull(result); //kontrollime et olemasolev õppejõud on alles
            Assert.Equal(createdLecturer.Id, result.Id);
            Assert.Equal("Test", result.FirstName);
            Assert.Equal("Õppejõud", result.LastName);
        }

        /// <summary>
        /// Test kontrollib, et olematu id-ga õppejõu muutmisel tagastatakse null ja vanad andmed ei muutu.
        /// </summary>
        [Fact]
        public async Task ShouldNot_UpdateLecturer_WhenIdDoesNotExist()
        {
            //ülesseade
            LecturerDTO lecturer = MockLecturerDTOData();
            var createdLecturer = await Svc<ILecturersServices>().Create(lecturer);

            var dto = new LecturerDTO();
            dto.Id = Guid.NewGuid();
            dto.FirstName = "Jaan";
            dto.LastName = "Tamm";
            dto.Qualifications = "Doktorikraad";

            //tegevus
            var result = await Svc<ILecturersServices>().Update(dto);
            var oldLecturer = await Svc<ILecturersServices>().DetailAsync(createdLecturer.Id);

            //kontroll
            Assert.Null(result); //kontrollime et midagi ei muudetud
            Assert.NotNull(oldLecturer); //kontrollime et vana õppejõud on alles
            //kontrollime et vana õppejõu andmed ei muutunud
            Assert.Equal("Test", oldLecturer.FirstName);
            Assert.Equal("Õppejõud", oldLecturer.LastName);
            Assert.Equal("Bakalaureusekraad", oldLecturer.Qualifications);
        }

        /// <summary>
        /// Test kontrollib, et kui andmeid ei anta (null), siis õppejõudu ei lisata.
        /// </summary>
        [Fact]
        public async Task ShouldNot_AddNewLecturer_WhenDtoIsNull()
        {
            //ülesseade
            LecturerDTO lecturer = MockLecturerDTOData();
            var createdLecturer = await Svc<ILecturersServices>().Create(lecturer);

            //tegevus
            var result = await Svc<ILecturersServices>().Create(null);
            var oldLecturer = await Svc<ILecturersServices>().DetailAsync(createdLecturer.Id);

            //kontroll
            Assert.Null(result); //kontrollime et uut objekti ei loodud
            Assert.NotNull(oldLecturer); //kontrollime et vana õppejõud on alles
            Assert.Equal(createdLecturer.Id, oldLecturer.Id);
            Assert.Equal("Test", oldLecturer.FirstName);
            Assert.Equal("Õppejõud", oldLecturer.LastName);
        }

        /// <summary>
        /// Test kontrollib, et kui muutmiseks andmeid ei anta (null), siis õppejõu andmed ei muutu.
        /// </summary>
        [Fact]
        public async Task ShouldNot_UpdateLecturer_WhenDtoIsNull()
        {
            //ülesseade
            LecturerDTO lecturer = MockLecturerDTOData();
            var createdLecturer = await Svc<ILecturersServices>().Create(lecturer);

            //tegevus
            var result = await Svc<ILecturersServices>().Update(null);
            var oldLecturer = await Svc<ILecturersServices>().DetailAsync(createdLecturer.Id);

            //kontroll
            Assert.Null(result); //kontrollime et midagi ei muudetud
            Assert.NotNull(oldLecturer); //kontrollime et õppejõud on alles
            //kontrollime et andmed jäid samaks
            Assert.Equal("Test", oldLecturer.FirstName);
            Assert.Equal("Õppejõud", oldLecturer.LastName);
            Assert.Equal("Bakalaureusekraad", oldLecturer.Qualifications);
        }

        private LecturerDTO MockLecturerDTOData()
        {
            return new LecturerDTO
            {
                FirstName = "Test",
                LastName = "Õppejõud",
                Qualifications = "Bakalaureusekraad"
            };
        }
    }
}
