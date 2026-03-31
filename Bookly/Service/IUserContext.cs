namespace Bookly.Service
{
    public interface IUserContext
    {
        long UserId { get; }

        long? BranchId { get; }

        bool IsSuperuser { get; }

        bool IsOperator { get; }

        bool IsClient { get; }
    }
}
