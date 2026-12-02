namespace WebApplication1.Results
{
    /// <summary>
    /// Represents an operation result that includes a value when successful.
    /// </summary>
    public class GenericResult<T> : Result
    {
        /// <summary>
        /// Gets the operation's result value. This is the category details when the lookup succeeds.
        /// </summary>
        public T Value { get;  }
        protected GenericResult(bool isSuccess, T value, string error) : base(isSuccess, error)
            => Value = value;

        public static GenericResult<T> Success(T value)
            => new GenericResult<T>(true, value, string.Empty);

        public static GenericResult<T> Failure(string error)
            => new GenericResult<T>(false, default, error);
    }
}
