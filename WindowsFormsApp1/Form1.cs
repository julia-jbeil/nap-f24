using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using AForge.Video;
using AForge.Video.DirectShow;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private Dictionary<string, PictureBox> participantVideoBoxes = new Dictionary<string, PictureBox>();
        private RoomClient roomClient;
        private string sender_name = "";
    
        private FilterInfoCollection videoDevices; // To store available video devices
        private VideoCaptureDevice videoSource; // To capture video from the selected device
        private Bitmap currentFrame; // For storing current video frame


        private void UpdateLocalVideo()
        {
            // Initialize the local video PictureBox
            pictureBox1.Width = 500;
            pictureBox1.Height = 300;
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;

            this.Controls.Add(pictureBox1);
        }


        public Form1(string text)
        {
            sender_name = text;
            InitializeComponent();
            roomClient = new RoomClient(text,pictureBox1);

            // Attach event handlers
            roomClient.OnTextMessageReceived += DisplayTextMessage;
            roomClient.OnVideoFrameReceived += DisplayVideoFrame;

             // Add it to the form controls
        }

        private void DisplayTextMessage(string senderName, string messageText)
        {
            messagesListBox.Invoke((Action)(() =>
            {
                messagesListBox.Items.Add($"{senderName}: {messageText}");
            }));
        }

        private void DisplayVideoFrame(string senderName, byte[] frameData)
        {
            // Check if the participant's video box exists
            if (!participantVideoBoxes.ContainsKey(senderName))
            {
                // If not, create a new PictureBox for this participant
                var pictureBox = new PictureBox
                {
                    Width = 500,
                    Height = 600,
                  
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    BorderStyle = BorderStyle.FixedSingle,
                    Tag = senderName // Store the sender's name
                };

                // Add the PictureBox to the FlowLayoutPanel
                participantsPanel.Invoke((Action)(() =>
                {
                    participantsPanel.Controls.Add(pictureBox);
                }));

                // Add it to the dictionary
                participantVideoBoxes[senderName] = pictureBox;
            }

            // Update the PictureBox with the received video frame
            participantsPanel.Invoke((Action)(() =>
            {
                using (var ms = new MemoryStream(frameData))
                {
                    participantVideoBoxes[senderName].Image = Image.FromStream(ms);
                }
            }));
        }

        private async void buttonJoinRoom_Click(object sender, EventArgs e)
        {
            string roomId = textBoxRoomId.Text;
            await roomClient.SendMessage($"JOIN_ROOM:{roomId}");
            roomClient.StartMediaStreaming();
        }

        private async void buttonCreateRoom_Click(object sender, EventArgs e)
        {
            string roomId = Guid.NewGuid().ToString();
            await roomClient.SendMessage($"CREATE_ROOM:{roomId}");
            Console.WriteLine($"CREATE_ROOM:{roomId}");
            roomClient.StartMediaStreaming();
            UpdateLocalVideo();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            string messageText = textMessageBox.Text;

            if (!string.IsNullOrWhiteSpace(messageText))
            {
                await roomClient.SendMessage($"TEXT_MESSAGE:{sender_name}:{messageText}");
                textMessageBox.Clear();
            }
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await roomClient.ConnectToServer("127.0.0.1", 300);
            InitializeLocalVideo();
        }

        private void InitializeLocalVideo()
        {
            // Find available video devices
            videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);

            if (videoDevices.Count == 0)
            {
                MessageBox.Show("No video devices found.");
                return;
            }

            // Select the first available video device
            videoSource = new VideoCaptureDevice(videoDevices[0].MonikerString);
            videoSource.NewFrame += VideoSource_NewFrame;
            videoSource.Start();
        }

        private void VideoSource_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            // Update the local video PictureBox with the current frame
            currentFrame = (Bitmap)eventArgs.Frame.Clone();
            pictureBox1.Image = currentFrame;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Stop the video capture when the form is closing
            if (videoSource != null && videoSource.IsRunning)
            {
                videoSource.SignalToStop();
                videoSource.WaitForStop();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void participantsPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
