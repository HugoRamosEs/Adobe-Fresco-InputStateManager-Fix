using Adobe.Fresco.Fix.Updates;

namespace Adobe.Fresco.Fix.Test;

[TestClass]
public sealed class UpdateReminderTests
{
    private static readonly Version s_declined = new(1, 2, 0);

    private string _path = null!;

    [TestInitialize]
    public void ChooseFile() => _path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());

    [TestCleanup]
    public void DeleteFile() => File.Delete(_path);

    [TestMethod]
    public void IsSnoozed_NothingDeclined_ReturnsFalse() =>
        Assert.IsFalse(new UpdateReminder(_path).IsSnoozed(s_declined, DateTime.UtcNow));

    [TestMethod]
    public void IsSnoozed_DeclinedVersion_ReturnsTrueUntilItExpires()
    {
        UpdateReminder reminder = new(_path);
        reminder.Snooze(s_declined);

        Assert.IsTrue(reminder.IsSnoozed(s_declined, DateTime.UtcNow));
        Assert.IsTrue(reminder.IsSnoozed(s_declined, DateTime.UtcNow.AddDays(UpdateReminder.Days - 1)));
        Assert.IsFalse(reminder.IsSnoozed(s_declined, DateTime.UtcNow.AddDays(UpdateReminder.Days + 1)));
    }

    [TestMethod]
    public void IsSnoozed_NewerVersion_ReturnsFalse()
    {
        UpdateReminder reminder = new(_path);
        reminder.Snooze(s_declined);

        Assert.IsFalse(reminder.IsSnoozed(new Version(1, 3, 0), DateTime.UtcNow));
    }
}
