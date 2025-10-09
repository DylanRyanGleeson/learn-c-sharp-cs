namespace InheritanceExampleCliApp;

public abstract class Member
{
    int MemberID { get; set; }
    string Name { get; set; }
    double Fee { get; set; }

    public Member()
    {
        MemberID = 0;
        Name = "";
        Fee = 0.0;
    }

    public Member(int memberID, string name, double fee)
    {
        MemberID = memberID;
        Name = name;
        Fee = fee;
    }


    List<EventParticipation> EventHistory;

    public abstract void PrintDetails();
    public abstract void RecordResult(EventParticipation eventParticipation, string placement);
    public abstract void CheckUpgrade();
    public abstract void CheckStatus();
}


