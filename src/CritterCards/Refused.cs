namespace CritterCards;

/// <summary>Thrown when the shop refuses a command. Nothing is recorded when a command is refused.</summary>
public sealed class Refused(string reason) : Exception(reason);
