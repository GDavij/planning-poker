namespace Domain.Entities;

public class StoryPoint : IParticipantResource
{
    public long StoryId { get; init; }
    public Story Story { get; init; } = null!;
    
    public long AccountId { get; set; }
    public long MatchId { get; set; }
    public Participant Participant { get; set; } = null!;
    
    public short Points { get; private set; }

    public void RevaliateComplexityTo(short points)
    {
        Points = points;
    }

    private StoryPoint()
    { }

    public StoryPoint(Story story, short points, Participant participant)
    {
        StoryId = story.StoryId;
        Points = points;
        AccountId = participant.AccountId;
        MatchId = story.MatchId;
    }
}