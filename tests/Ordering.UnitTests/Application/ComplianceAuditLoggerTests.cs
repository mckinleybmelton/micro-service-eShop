using System.Text.RegularExpressions;
using eShop.Ordering.API.Application.Compliance;

namespace eShop.Ordering.UnitTests.Application;

[TestClass]
public class ComplianceAuditLoggerTests
{
    [TestMethod]
    public void LogHold_emits_structured_audit_with_order_actor_reason()
    {
        var sink = new CapturingLogger<ComplianceAuditLogger>();
        var audit = new ComplianceAuditLogger(sink);
        var when = DateTimeOffset.Parse("2026-12-07T16:00:00Z");

        audit.LogHold(42, ComplianceAuditLogger.SystemActor, ComplianceAuditLogger.AutomaticHoldReason, when);

        Assert.HasCount(1, sink.Entries);
        var entry = sink.Entries[0];
        Assert.AreEqual(LogLevel.Information, entry.Level);
        Assert.AreEqual("ComplianceAudit", entry.EventId.Name);
        Assert.Contains("Hold", entry.Message);
        Assert.Contains("42", entry.Message);
        Assert.Contains(ComplianceAuditLogger.SystemActor, entry.Message);
        Assert.Contains(ComplianceAuditLogger.AutomaticHoldReason, entry.Message);
        AssertNoPiiInTemplate(entry.Message);
    }

    [TestMethod]
    public void LogRelease_emits_who_when_why_for_ms17_hook()
    {
        var sink = new CapturingLogger<ComplianceAuditLogger>();
        var audit = new ComplianceAuditLogger(sink);
        var when = DateTimeOffset.Parse("2026-12-07T16:05:00Z");

        audit.LogRelease(7, "reviewer-sub-123", "Cleared for export to Canada", when);

        Assert.HasCount(1, sink.Entries);
        var entry = sink.Entries[0];
        Assert.Contains("Release", entry.Message);
        Assert.Contains("7", entry.Message);
        Assert.Contains("reviewer-sub-123", entry.Message);
        Assert.Contains("Cleared for export to Canada", entry.Message);
        AssertNoPiiInTemplate(entry.Message);
    }

    [TestMethod]
    public void LogReject_emits_who_when_why_for_ms17_hook()
    {
        var sink = new CapturingLogger<ComplianceAuditLogger>();
        var audit = new ComplianceAuditLogger(sink);
        var when = DateTimeOffset.Parse("2026-12-07T16:10:00Z");

        audit.LogReject(9, "reviewer-sub-456", "Destination not authorized for controlled part", when);

        Assert.HasCount(1, sink.Entries);
        var entry = sink.Entries[0];
        Assert.Contains("Reject", entry.Message);
        Assert.Contains("9", entry.Message);
        Assert.Contains("reviewer-sub-456", entry.Message);
        Assert.Contains("Destination not authorized for controlled part", entry.Message);
        AssertNoPiiInTemplate(entry.Message);
    }

    [TestMethod]
    public void RecordReleaseIfEnabled_no_ops_when_flag_off()
    {
        var audit = Substitute.For<IComplianceAuditLogger>();

        ComplianceAuditHooks.RecordReleaseIfEnabled(
            audit, auditLoggingEnabled: false, orderId: 1, actor: "r1", reason: "ok");

        audit.DidNotReceiveWithAnyArgs().LogRelease(default, default, default, default);
    }

    [TestMethod]
    public void RecordRejectIfEnabled_invokes_logger_when_flag_on()
    {
        var audit = Substitute.For<IComplianceAuditLogger>();
        var when = DateTimeOffset.Parse("2026-12-07T17:00:00Z");

        ComplianceAuditHooks.RecordRejectIfEnabled(
            audit, auditLoggingEnabled: true, orderId: 3, actor: "r2", reason: "denied", when);

        audit.Received(1).LogReject(3, "r2", "denied", when);
    }

    private static void AssertNoPiiInTemplate(string message)
    {
        // Platform §8: never log customer names, addresses, or payment details.
        Assert.DoesNotMatchRegex(
            new Regex(@"(?i)\b(customername|buyername|street|address|zipcode|paymenttoken|cardnumber)\b"),
            message);
    }

    private sealed class CapturingLogger<T> : ILogger<T>
    {
        public List<LogEntry> Entries { get; } = [];

        public IDisposable BeginScope<TState>(TState state) where TState : notnull => NullScope.Instance;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception exception,
            Func<TState, Exception, string> formatter)
        {
            Entries.Add(new LogEntry(logLevel, eventId, formatter(state, exception)));
        }

        public sealed record LogEntry(LogLevel Level, EventId EventId, string Message);

        private sealed class NullScope : IDisposable
        {
            public static readonly NullScope Instance = new();
            public void Dispose() { }
        }
    }
}
