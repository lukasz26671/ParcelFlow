using ParcelFlow.Domain.Common;

namespace ParcelFlow.Domain.Extensions;

public static class ResultExtensions
{
    extension<T>(Result<T> result) where T: notnull {
        public bool IsError => result.Value is Error;

        public bool IsSuccess => !result.IsError;

        public void Match(Action<T> onSuccess, Action<Error> onError)
        {
            switch (result)
            {
                case T val:
                    onSuccess(val);
                    break;
                case Error err:
                    onError(err);
                    break;
            }
        }

        public Task Match(Func<T, Task> onSuccess, Func<Error, Task> onError)
            => result switch
            {
                T val => onSuccess(val),
                Error err => onError(err),
                _ => throw new ArgumentNullException("Can't match on a null result", innerException: null)
            };

        public Task<TResult> Match<TResult>(Func<T, Task<TResult>> onSuccess, Func<Error, Task<TResult>> onError)
            => result switch
            {
                T val => onSuccess(val),
                Error err => onError(err),
                _ => throw new ArgumentNullException("Can't match on a null result", innerException: null)
            };
    }
}
