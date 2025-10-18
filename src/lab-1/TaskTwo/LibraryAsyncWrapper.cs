using System.Collections.Concurrent;

namespace TaskTwo;

public class LibraryAsyncWrapper : ILibraryOperationHandler, IRequestClient
{
    private readonly ConcurrentDictionary<Guid, TaskCompletionSource<ResponseModel>> _requests;
    private readonly ILibraryOperationService _libraryOperationService;

    public LibraryAsyncWrapper(ILibraryOperationService libraryOperationService)
    {
        _libraryOperationService = libraryOperationService;

        _requests = new ConcurrentDictionary<Guid, TaskCompletionSource<ResponseModel>>();
    }

    public void HandleOperationResult(Guid requestId, byte[] data)
    {
        if (_requests.TryGetValue(requestId, out TaskCompletionSource<ResponseModel>? tcs))
        {
            tcs.TrySetResult(new ResponseModel(data));
        }
    }

    public void HandleOperationError(Guid requestId, Exception exception)
    {
        if (_requests.TryGetValue(requestId, out TaskCompletionSource<ResponseModel>? tcs))
        {
            tcs.TrySetException(exception);
        }
    }

    public async Task<ResponseModel> SendAsync(RequestModel request, CancellationToken cancellationToken)
    {
        var tcs = new TaskCompletionSource<ResponseModel>();
        var requestId = Guid.NewGuid();

        if (cancellationToken.IsCancellationRequested)
        {
            tcs.TrySetCanceled(cancellationToken);
            return await tcs.Task;
        }

        await using CancellationTokenRegistration registration = cancellationToken.Register(() =>
        {
            tcs.TrySetCanceled(cancellationToken);
        });

        _requests[requestId] = tcs;

        _libraryOperationService.BeginOperation(requestId, request, cancellationToken);

        return await tcs.Task;
    }
}