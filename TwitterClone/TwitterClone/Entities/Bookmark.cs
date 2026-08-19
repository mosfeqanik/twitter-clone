namespace TwitterClone.Entities;

public class Bookmark
{
    private Guid _id;
    public Bookmark()
    {
        _id = Guid.NewGuid();
    }
    public Guid TweetId { get; }
    public Guid UserId { get; }
    public DateTime BookMarkedA { get; } = DateTime.UtcNow;

}