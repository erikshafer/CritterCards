using Bobcat;
using Bobcat.Engine;
using Wolverine.Bobcat.Http;

namespace CritterCards.Specs;

/// <summary>
/// A spec in Bobcat's step vocabulary, on the shop's host. It empties the store before each spec, and fails the spec
/// when a step found a wrong, which Bobcat.TUnit 1.3.8 still does not do on its own.
/// </summary>
public abstract class ShopSpec(ShopHost shop) : WolverineHttpSpec(shop.Host)
{
    /// <summary>The shop's host the spec runs on.</summary>
    public ShopHost Shop { get; } = shop;

    [Before(Test)]
    public Task EmptyTheStore() => ResetAsync();

    /// <summary>
    /// The act: Wolverine handles the command as a message, in this process, and at once. Bobcat's own WhenReceived
    /// sends it to a local queue instead, so a refusal would not come back to the act.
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
