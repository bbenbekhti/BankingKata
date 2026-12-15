using System.Runtime.Serialization;

namespace BankingKata.Exceptions
{
    /// <summary>
    /// Exception indiquant que le tir n'est pas valide
    /// </summary>
    [Serializable]
    public class BankTransactionException : Exception
    {
        public BankTransactionException()
          : base()
        {
        }

        public BankTransactionException(string message)
            : base(message)
        {
        }

        public BankTransactionException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        protected BankTransactionException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}