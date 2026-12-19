using System;

namespace practical.Unit1
{
    // 1. Event data: EventArgs itself carries nothing, so we extend it
    public class VideoEventArgs : EventArgs
    {
        public string VideoTitle { get; private set; }

        public VideoEventArgs(string videoTitle)
        {
            VideoTitle = videoTitle;
        }
    }

    // 2. Delegate: sender = who raised the event, e = the event data
    public delegate void NewVideoOperationEventHandler(object sender, VideoEventArgs e);

    // 3. Publisher
    public class VideoController
    {
        public string ChannelName { get; private set; }

        public event NewVideoOperationEventHandler? VideoUpload;

        public VideoController(string channelName)
        {
            ChannelName = channelName;
        }

        public void OnVideoUpload(string videoTitle)
        {
            if (VideoUpload != null)
            {
                VideoEventArgs e = new VideoEventArgs(videoTitle);
                VideoUpload(this, e);   // this = the VideoController raising the event
            }
        }
    }

    // 4. Subscriber
    public class User
    {
        public string UserName { get; private set; }

        public User(string name)
        {
            UserName = name;
        }

        public void NewVideoNotification(object sender, VideoEventArgs e)
        {
            VideoController channel = (VideoController)sender;
            Console.WriteLine($"{UserName}: {e.VideoTitle} is uploaded on {channel.ChannelName}. Do check it!");
        }
    }
}
