namespace YoudemyBackend.Agents
{
    public interface IAgent<TContext>
    {
        Task<string> RunAsync(TContext context, CancellationToken cancellationToken = default);
    }
}
