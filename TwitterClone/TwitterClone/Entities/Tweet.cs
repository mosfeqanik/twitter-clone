namespace TwitterClone.Entities;

public class Tweet
{
    private Guid _id;
    private Guid _authorId;
    private string _content;

    public Guid Id
    {
        get { return _id; }
    }

    public Guid AuthorId
    {
        get { return _authorId; }
    }

    public String Content
    {
        get { return _content; }
        set { _content = value; }
    }
}