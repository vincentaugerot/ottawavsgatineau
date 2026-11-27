namespace OttawaVsGatineau.Domain.Waitlist;

// The language in which a person on the waitlist wants to hear about the detailed report. The API reads and writes its code
// (WaitlistNames of the contract of the module), never the name nor the number of its member.
public enum WaitlistLanguage
{
    French = 1,
    English = 2,
}
