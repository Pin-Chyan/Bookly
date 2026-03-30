namespace Bookly.Test.Crud
{
    public interface ICrudTest
    {
        Task CrudTest();

        Task Create();

        Task Read();

        Task Update();

        Task Delete();
    }
}
