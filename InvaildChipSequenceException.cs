using System;

public class InvalidChipSequenceException : Exception
{
    public InvalidChipSequenceException()
    {
    }

    public InvalidChipSequenceException(string message)
        : base(message)
    {
    }

    public InvalidChipSequenceException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
