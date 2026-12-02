namespace WebApplication1.Results
{
    /// <summary>
    /// Describes whether an operation succeeded and any associated error.
    /// </summary>
    public class Result
    {
        /// <summary>
        /// Gets whether the operation succeeded.
        /// </summary>
        public bool IsSuccess { get; }

        /// <summary>
        /// Gets whether the operation failed.
        /// </summary>
        public bool IsFailure => !IsSuccess;

        /// <summary>
        /// Gets the error message, or an empty string when the operation succeeded.
        /// </summary>
        public string Error { get; }

        protected Result(bool isSuccess, string error)
        {
            IsSuccess = isSuccess;
            Error = error;
        }

        public static Result Success() => new Result(true, string.Empty);
        public static Result Failure(string error) => new Result(false, error);

    }
}
