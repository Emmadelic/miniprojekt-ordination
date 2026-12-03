using shared.Model;

namespace ordination_test;

[TestClass]
public class OrdinationTest
{
    // Ordination
    [TestMethod]
    public void TC9_AntalDage_GiverTreDage()
    {
        var medicin = new Laegemiddel("Testmedicin", 0.1, 0.15, 0.16, "Styk");
        var start = new DateTime(2024, 1, 23);
        var slut = new DateTime(2024, 1, 26);

        var ordination = new DagligFast(start, slut, medicin, 2, 1, 0, 1);

        Assert.AreEqual(3, ordination.antalDage());
    }

    // DagligFast
    [TestMethod]
    public void TC10_DoegnDosis_GiverFireEnheder()
    {
        var medicin = new Laegemiddel("Testmedicin", 0.1, 0.15, 0.16, "Styk");
        var start = new DateTime(2024, 1, 23);
        var slut = new DateTime(2024, 1, 26);

        var ordination = new DagligFast(start, slut, medicin, 2, 1, 0, 1);

        Assert.AreEqual(4.0, ordination.doegnDosis());
    }

    // DagligSkaev
    [TestMethod]
    public void TC11_DoegnDosis_GiverTreEnheder()
    {
        var medicin = new Laegemiddel("Testmedicin", 0.1, 0.15, 0.16, "Styk");
        var start = new DateTime(2024, 1, 23);
        var slut = new DateTime(2024, 1, 26);

        var ordination = new DagligSkæv(start, slut, medicin);
        ordination.opretDosis(start.AddHours(9.5), 2);
        ordination.opretDosis(start.AddHours(14.5), 1);

        Assert.AreEqual(3.0, ordination.doegnDosis());
    }

    // PN
    [TestMethod]
    public void TC12_DoegnDosis_GiverToEnheder()
    {
        var medicin = new Laegemiddel("Testmedicin", 0.1, 0.15, 0.16, "Styk");
        var start = new DateTime(2024, 1, 23);
        var slut = new DateTime(2024, 1, 26);

        var ordination = new PN(start, slut, 3, medicin);
        ordination.givDosis(new Dato { dato = start });
        ordination.givDosis(new Dato { dato = start.AddDays(2) });

        Assert.AreEqual(2.0, ordination.doegnDosis());
    }
}