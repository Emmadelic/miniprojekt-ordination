namespace ordination_test;

using Microsoft.EntityFrameworkCore;

using Service;
using Data;
using shared.Model;

[TestClass]
public class ServiceTest
{
    private DataService service;

    [TestInitialize]
    public void SetupBeforeEachTest()
    {
        var optionsBuilder = new DbContextOptionsBuilder<OrdinationContext>();
        optionsBuilder.UseInMemoryDatabase(databaseName: "test-database");
        var context = new OrdinationContext(optionsBuilder.Options);
        service = new DataService(context);
        service.SeedData();
    }

    [TestMethod]
    public void PatientsExist()
    {
        Assert.IsNotNull(service.GetPatienter());
    }

    [TestMethod]
    public void OpretDagligFast()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        Assert.AreEqual(1, service.GetDagligFaste().Count());

        service.OpretDagligFast(patient.PatientId, lm.LaegemiddelId,
            2, 2, 1, 0, DateTime.Now, DateTime.Now.AddDays(3));

        Assert.AreEqual(2, service.GetDagligFaste().Count());
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void TestAtKodenSmiderEnException()
    {
        // Herunder skal man så kalde noget kode,
        // der smider en exception.

        // Hvis koden _ikke_ smider en exception,
        // så fejler testen.

        Console.WriteLine("Her kommer der ikke en exception. Testen fejler.");
    }

    [TestMethod]
    public void TC4_GyldigtCpr_FinderJaneJensen()
    {
        var patient = service.FindPatientEfterCpr("121256-0512");

        Assert.AreEqual("Jane Jensen", patient?.navn);
    }

    [TestMethod]
    public void TC5_BeregnerAnbefaletDosis()
    {
        var patient = service.GetPatienter()
            .Single(p => p.navn == "Jane Jensen");

        var medicin = service.GetLaegemidler()
            .Single(m => m.navn == "Acetylsalicylsyre");

        double dosis = service.GetAnbefaletDosisPerDøgn(
            patient.PatientId, medicin.LaegemiddelId);

        Assert.AreEqual(9.51, dosis, 0.001);
    }

    [TestMethod]
    public void TC6_SlutdatoFoerStartdato_Afvises()
    {
        var patient = service.GetPatienter().First();
        var medicin = service.GetLaegemidler().First();

        var startDato = new DateTime(2024, 1, 23);
        var slutDato = new DateTime(2024, 1, 21);

        Assert.ThrowsException<ArgumentException>(() =>
            service.OpretPN(patient.PatientId, medicin.LaegemiddelId, 1, startDato, slutDato));
    }

    [TestMethod]
    public void TC7_SammeStartOgSlutdato_Afvises()
    {
        var patient = service.GetPatienter().First();
        var medicin = service.GetLaegemidler().First();
        var dato = new DateTime(2024, 1, 23);

        Assert.ThrowsException<ArgumentException>(() =>
            service.OpretPN(patient.PatientId, medicin.LaegemiddelId,
                1, dato, dato));
    }

    [TestMethod]
    public void TC8_GyldigeDatoer_OpretterPN()
    {
        var patient = service.GetPatienter().First();
        var medicin = service.GetLaegemidler().First();

        var startDato = new DateTime(2024, 1, 23);
        var slutDato = new DateTime(2024, 1, 26);

        int antalFoer = patient.ordinationer.Count;

        service.OpretPN(patient.PatientId, medicin.LaegemiddelId,
            1, startDato, slutDato);

        Assert.AreEqual(antalFoer + 1, patient.ordinationer.Count);
    }
}