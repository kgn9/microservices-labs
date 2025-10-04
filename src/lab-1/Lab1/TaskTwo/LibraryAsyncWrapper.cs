using System.Collections.Concurrent;

namespace Lab1.TaskTwo;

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

    public Task<ResponseModel> SendAsync(RequestModel request, CancellationToken cancellationToken)
    {
        var tcs = new TaskCompletionSource<ResponseModel>();
        var requestId = Guid.NewGuid();

        if (cancellationToken.IsCancellationRequested)
        {
            tcs.TrySetCanceled(cancellationToken);
            return tcs.Task;
        }

        var timeout = new TimeSpan(0, 1, 0);
        var timeoutTokenSource = new CancellationTokenSource();
        timeoutTokenSource.CancelAfter(timeout);

        var linkedTokenSource = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken,
            timeoutTokenSource.Token);

        _requests.TryAdd(requestId, tcs);

        CancellationTokenRegistration registration = linkedTokenSource.Token.Register(() =>
        {
            if (_requests.TryGetValue(requestId, out TaskCompletionSource<ResponseModel>? cancelledTcs))
            {
                cancelledTcs.TrySetCanceled(linkedTokenSource.Token);
            }
        });

        try
        {
            _libraryOperationService.BeginOperation(requestId, request, linkedTokenSource.Token);
        }
        catch (Exception e)
        {
            registration.Dispose();
            tcs.TrySetException(e);
        }

        return tcs.Task;
    }
}