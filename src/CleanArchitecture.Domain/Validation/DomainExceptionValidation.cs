using System;

namespace CleanArchitecture.Domain.Validation
{
    public class DomainExceptionValidation : Exception
    {
        public DomainExceptionValidation(string error) : base(error) { }

        public static void When([System.Diagnostics.CodeAnalysis.DoesNotReturnIf(true)] bool hasError, string error)
        {
            if (hasError)
                throw new DomainExceptionValidation(error);
        }
    }
}
