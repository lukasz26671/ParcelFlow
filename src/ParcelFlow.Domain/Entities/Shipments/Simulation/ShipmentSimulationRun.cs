namespace ParcelFlow.Domain.Entities.Shipments.Simulation;

public sealed class ShipmentSimulationRun
{
    private ShipmentSimulationRun()
    {
    }

    public ShipmentSimulationRunId Id { get; private set; }
    public ShipmentSimulationMode Mode { get; private set; }
    public ShipmentSimulationRunStatus Status { get; private set; } = ShipmentSimulationRunStatus.Idle;
    public DateTimeOffset? RangeFromUtc { get; private set; }
    public DateTimeOffset? RangeToUtc { get; private set; }
    public DateTimeOffset? CurrentVirtualDateUtc { get; private set; }
    public long TurnNumber { get; private set; }
    public long Seed { get; private set; }
    public double SpeedMultiplier { get; private set; } = 1d;
    public int MaxShipmentsPerTick { get; private set; } = 25;
    public long StepsCompleted { get; private set; }
    public int DeliveredCount { get; private set; }
    public int ReturnedCount { get; private set; }
    public int ExceptionCount { get; private set; }
    public string? LastError { get; private set; }
    public string? LastCompletedTurnId { get; private set; }
    public string? LeaseOwner { get; private set; }
    public DateTimeOffset? LeaseUntilUtc { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public ICollection<ShipmentSimulationDecisionLog> DecisionLogs { get; private set; } =
        new List<ShipmentSimulationDecisionLog>();

    public static ShipmentSimulationRun CreateIdle(DateTimeOffset nowUtc) =>
        new()
        {
            Id = ShipmentSimulationRunId.New(),
            Status = ShipmentSimulationRunStatus.Idle,
            Mode = ShipmentSimulationMode.Live,
            Seed = nowUtc.UtcTicks,
            SpeedMultiplier = 1d,
            MaxShipmentsPerTick = 25,
            CreatedAtUtc = nowUtc,
            UpdatedAtUtc = nowUtc,
        };

    public void ConfigureAndStart(
        ShipmentSimulationMode mode,
        DateTimeOffset? rangeFromUtc,
        DateTimeOffset? rangeToUtc,
        long seed,
        double speedMultiplier,
        int maxShipmentsPerTick,
        DateTimeOffset nowUtc)
    {
        Mode = mode;
        // Live must drop any previous historical window and virtual calendar.
        if (mode == ShipmentSimulationMode.Live)
        {
            RangeFromUtc = null;
            RangeToUtc = null;
            CurrentVirtualDateUtc = nowUtc;
        }
        else
        {
            RangeFromUtc = rangeFromUtc;
            RangeToUtc = rangeToUtc;
            CurrentVirtualDateUtc = rangeFromUtc?.Date ?? nowUtc.Date;
        }

        TurnNumber = 0;
        Seed = seed;
        SpeedMultiplier = Math.Clamp(speedMultiplier, 0.25d, 64d);
        MaxShipmentsPerTick = Math.Clamp(maxShipmentsPerTick, 1, 500);
        StepsCompleted = 0;
        DeliveredCount = 0;
        ReturnedCount = 0;
        ExceptionCount = 0;
        LastError = null;
        LastCompletedTurnId = null;
        ClearLease();
        Status = ShipmentSimulationRunStatus.Running;
        Touch(nowUtc);
    }

    public void Pause(DateTimeOffset nowUtc)
    {
        Status = ShipmentSimulationRunStatus.Paused;
        ClearLease();
        Touch(nowUtc);
    }

    public void Resume(DateTimeOffset nowUtc)
    {
        Status = ShipmentSimulationRunStatus.Running;
        LastError = null;
        Touch(nowUtc);
    }

    public void Stop(DateTimeOffset nowUtc)
    {
        Status = ShipmentSimulationRunStatus.Stopped;
        ClearLease();
        Touch(nowUtc);
    }

    public void Complete(DateTimeOffset nowUtc)
    {
        Status = ShipmentSimulationRunStatus.Completed;
        ClearLease();
        Touch(nowUtc);
    }

    public void Fail(string error, DateTimeOffset nowUtc)
    {
        LastError = error;
        Status = ShipmentSimulationRunStatus.Failed;
        ClearLease();
        Touch(nowUtc);
    }

    public bool TryAcquireLease(string owner, DateTimeOffset nowUtc, TimeSpan leaseDuration)
    {
        if (Status != ShipmentSimulationRunStatus.Running)
        {
            return false;
        }

        if (LeaseUntilUtc is { } until &&
            until > nowUtc &&
            !string.Equals(LeaseOwner, owner, StringComparison.Ordinal))
        {
            return false;
        }

        LeaseOwner = owner;
        LeaseUntilUtc = nowUtc.Add(leaseDuration);
        Touch(nowUtc);
        return true;
    }

    public void ReleaseLease(string owner, DateTimeOffset nowUtc)
    {
        if (!string.Equals(LeaseOwner, owner, StringComparison.Ordinal))
        {
            return;
        }

        ClearLease();
        Touch(nowUtc);
    }

    public bool HasCompletedTurn(string turnId) =>
        string.Equals(LastCompletedTurnId, turnId, StringComparison.Ordinal);

    public void SetVirtualDate(DateTimeOffset? virtualDateUtc, DateTimeOffset nowUtc)
    {
        if (virtualDateUtc is not null)
        {
            CurrentVirtualDateUtc = virtualDateUtc;
        }

        Touch(nowUtc);
    }

    public void CompleteTurn(long turnNumber, string turnId, int stepsInTurn, DateTimeOffset nowUtc)
    {
        TurnNumber = turnNumber;
        LastCompletedTurnId = turnId;
        StepsCompleted += stepsInTurn;
        Touch(nowUtc);
    }

    public void RecordScenario(SimulationScenario scenario)
    {
        switch (scenario)
        {
            case SimulationScenario.Deliver:
                DeliveredCount++;
                break;
            case SimulationScenario.Return:
                ReturnedCount++;
                break;
            case SimulationScenario.TransportProblem:
                ExceptionCount++;
                break;
        }
    }

    public void ClearError(DateTimeOffset nowUtc)
    {
        LastError = null;
        Touch(nowUtc);
    }

    private void ClearLease()
    {
        LeaseOwner = null;
        LeaseUntilUtc = null;
    }

    private void Touch(DateTimeOffset nowUtc) => UpdatedAtUtc = nowUtc;
}
