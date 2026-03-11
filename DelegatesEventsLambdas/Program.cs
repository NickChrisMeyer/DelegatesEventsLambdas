namespace DelegatesEventsLambdas
{
    // Step 1: Create a delegate
    public delegate void Notification(string message);

    // Step 5: Create a class with an event
    internal class MessageService
    {
        public event Notification? MessageSent;

        // Step 7: Trigger the event when a message is sent
        public void SendMessage(string message)
        {
            MessageSent?.Invoke(message);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Step 3: Assign the method to a delegate
            Notification notify = PrintColoredMessage;

            // Step 4: Invoke the delegate
            notify("Hello, World!");

            var messageService = new MessageService();

            // Step 6: Subscribe to the event with a lambda expression
            messageService.MessageSent += message =>
            {
                PrintColoredMessage($"Event received: {message}");
            };

            messageService.SendMessage("Hello from event!");
        }

        // Step 2: Create a method that prints a colour formatted message
        static void PrintColoredMessage(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(message);
            Console.ResetColor();
        }
    }
}
