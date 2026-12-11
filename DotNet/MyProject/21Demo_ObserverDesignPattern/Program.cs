namespace _21Demo_ObserverDesignPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var channel = new YouTubeChannel("Bonaventure Systems");

            var john = new Subscriber("John");
            var alice = new Subscriber("Alice");
            var david = new Subscriber("David");

            //Subscribe
            channel.NewVideoUploaded += john.ReceiveNotification;
            channel.NewVideoUploaded += alice.ReceiveNotification;
            channel.NewVideoUploaded += david.ReceiveNotification;

            channel.UploadVideo("Observer Desing Pattern in C#");

            Console.WriteLine("\nAlice unsubscribes...\n");
            channel.NewVideoUploaded -= alice.ReceiveNotification;

            channel.UploadVideo("Factory Desing Pattern in C#");

            Console.ReadKey();

        }
    }
    //Observer
    public class Subscriber
    {
        private string _Name;
        public Subscriber(string name)
        {
            _Name=name;
        }
        public void ReceiveNotification(string videoTitle)
        {
            Console.WriteLine(
                $"{_Name} : you have received notification : New Video Uploaded " +
                $"-{videoTitle}");
        }

    }
    //Publisher /Subject
    public class YouTubeChannel 
    {
        private string _ChannelName;
        public YouTubeChannel(string channelname)
        {
            _ChannelName = channelname;
        }
        //Delegate
        public delegate void VideoUploadedHandler(string videoTitle);

        //Event
        public event VideoUploadedHandler NewVideoUploaded;

        public void UploadVideo(string videoTitle)
        {
            Console.WriteLine($"\n{_ChannelName} uploaded new video : {videoTitle}");

            NewVideoUploaded?.Invoke(videoTitle);
        }

        //You cna invoke an event here if there is a valid coupling with delegate happend to the prior 

        //NewVideoUploaded?.Invoke(videoTitle);
    }
}
