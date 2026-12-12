using Bobcat;
using Bobcat.Engine;
using Wolverine.Bobcat.Http;

namespace CritterCards.Specs;

/// <summary>
/// A spec in Bobcat's step vocabulary, on the shop's host. It empties the store before each spec, and fails the spec
/// when a step found a wrong, which Bobcat.TUnit 1.3.7 does not do on its own.
/// </summary>
public abstract class ShopSpec(ShopHost shop) : WolverineHttpSpec(shop.Host)
{
    [Before(Test)]
    public Task EmptyTheStore() => ResetAsync();

    /// <summary>
    /// The act: Wolverine handles the command as a message, in this process. Bobcat's own WhenReceived sends it, which
    /// the shop's host, in mediator-only mode, does not allow.
    /// </summary>
    [EventModelRole(SliceRole.Command, nameof(command))]
    [EventModelTrigger(ActTrigger.MessageHandler)]
    public Task WhenInvoked(object command) =>
        WhenTracked($"{command.GetType().Name} is received", bus => bus.InvokeAsync(command));

    /// <summary>Fails the spec with every wrong its steps found.</summary>
    [After(Test)]
    public void FailOnAWrongStep()
    {
        if (ScenarioRecorder.Current?.GatheredFailures() is { Length: > 0 } failures)
            throw new SpecAssertionException(failures);
    }
}
