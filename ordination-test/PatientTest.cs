using Service;
using Data;
using Microsoft.EntityFrameworkCore;

namespace ordination_test;
using shared.Model;

[TestClass]
public class PatientTest
{
    [TestMethod]
    public void PatientHasName()
    {
        string cpr = "160563-1234";
        string navn = "John";
        double vægt = 83;

        Patient patient = new Patient(cpr, navn, vægt);
        Assert.AreEqual(navn, patient.navn);
    }


    [TestMethod]
    public void TestDerAltidFejler()
    {
        string cpr = "160563-1234";
        string navn = "John";
        double vægt = 83;

        Patient patient = new Patient(cpr, navn, vægt);
        Assert.AreEqual("Egon", patient.navn);
    }

    [TestMethod] //TC1
    public void ForMangeCPRNumre()
    {
        var patient = new Patient("051102-28012", "Testperson", 70);

        Assert.IsFalse(patient.HarKorrektAntalCifre());
    }

    [TestMethod] //TC2
    public void ForLidtCPRNumre()
    {
        var patient = new Patient("051102-283", "Testperson", 70);

        Assert.IsFalse(patient.HarKorrektAntalCifre());
    }

    [TestMethod] //TC3
    public void UkendtCPRNummer()
    {
        var options = new DbContextOptionsBuilder<OrdinationContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new OrdinationContext(options);
        var service = new DataService(context);

        service.SeedData();

        var patient = service.GetPatient("220802-2345");

        Assert.IsNull(patient);
    }
}