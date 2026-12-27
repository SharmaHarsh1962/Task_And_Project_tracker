using System;

namespace Task_And_Project_tracker
{
    public class InvalidTaskException : Exception
    {
        public InvalidTaskException(string message) : base(message)
        {
        }
    }
}