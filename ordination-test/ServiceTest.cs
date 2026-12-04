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
    [ExpectedException(typeof(ArgumentException))]
    public void OpretPN_TestAtKodenSmiderEnException()
    {
        var medicin = service.GetLaegemidler().First();
        var start = new DateTime(2024, 1, 23);
        var slut = new DateTime(2024, 1, 26);

        service.OpretPN(-1, medicin.LaegemiddelId, 1, start, slut);
    }

    [TestMethod] //TC4
    public void GyldigtCpr_FinderJaneJensen()
    {
        var patient = service.FindPatientEfterCpr("121256-0512");

        Assert.AreEqual("Jane Jensen", patient?.navn);
    }

    [TestMethod] //TC5
    public void BeregnerAnbefaletDosis()
    {
        var patienter = service.GetPatienter();
        var medicin = service.GetLaegemidler()
            .Single(m => m.navn == "Acetylsalicylsyre");

        var let = patienter.Single(p => p.navn == "Sofie Nielsen");
        var normal = patienter.Single(p => p.navn == "Jane Jensen");
        var tung = patienter.Single(p => p.navn == "Sara Kristensen");

        var letDosis = service.GetAnbefaletDosisPerDøgn(let.PatientId, medicin.LaegemiddelId);
        var normalDosis = service.GetAnbefaletDosisPerDøgn(normal.PatientId, medicin.LaegemiddelId);
        var tungDosis = service.GetAnbefaletDosisPerDøgn(tung.PatientId, medicin.LaegemiddelId);

        Assert.AreEqual(2.0, letDosis, 0.001);
        Assert.AreEqual(9.51, normalDosis, 0.001);
        Assert.AreEqual(20.8, tungDosis, 0.001);
    }

    [TestMethod] //TC6
    public void SlutdatoFoerStartdato_Afvises()
    {
        var patient = service.GetPatienter().First();
        var medicin = service.GetLaegemidler().First();

        var startDato = new DateTime(2024, 1, 23);
        var slutDato = new DateTime(2024, 1, 21);

        Assert.ThrowsException<ArgumentException>(() =>
            service.OpretPN(patient.PatientId, medicin.LaegemiddelId, 1, startDato, slutDato));
    }

    [TestMethod] //TC7
    public void SammeStartOgSlutdato_Afvises()
    {
        var patient = service.GetPatienter().First();
        var medicin = service.GetLaegemidler().First();
        var dato = new DateTime(2024, 1, 23);

        Assert.ThrowsException<ArgumentException>(() =>
            service.OpretPN(patient.PatientId, medicin.LaegemiddelId,
                1, dato, dato));
    }

    [TestMethod] //TC8
    public void GyldigeDatoer_OpretterPN()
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