using NAudio.Wave;
using System;
using System.Windows.Forms;

namespace MP3_Multimedia
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        IWavePlayer Player = new WaveOut();
        AudioFileReader AFR;
        string[] ListAudio;
        int Count = 0;
        float sound = 0;

        private void OneSound_Click(object sender, EventArgs e)
        {

            var di = new OpenFileDialog();
            di.Filter = "MP3 Files|*.mp3";
            var rs = di.ShowDialog();
            if (rs == DialogResult.OK)
            {
                AFR = new AudioFileReader(di.FileName);
                Player.Init(AFR);
                Player.Play();
            }
        }


        private void Play_Click(object sender, EventArgs e)
        {
            Player.Play();
        }

        private void Stop_Click(object sender, EventArgs e)
        {
            Player.Pause();

        }

        private void MultiSound_Click(object sender, EventArgs e)
        {
            Count = 0;
            ListAudio = null;
            var di = new OpenFileDialog();
            di.Filter = "MP3 Files|*.mp3";
            di.Multiselect = true;
            var rs = di.ShowDialog();
            if (rs == DialogResult.OK)
            {
                ListAudio = di.FileNames;
                if (ListAudio.Length >= 2)
                {
                    AFR = new AudioFileReader(ListAudio[0]);
                    Player.Init(AFR);
                    Player.Play();
                }
                else
                {
                    MessageBox.Show(" قم بأختيار أثنين أو أكثر من الملفات الصوتية ");
                }
            }
        }

        private void RightStep_Click(object sender, EventArgs e)
        {
            if (ListAudio != null && Count < ListAudio.Length - 1)
            {
                Player.Dispose();
                Count++;
                if (Count <= ListAudio.Length - 1)
                {
                    AFR = new AudioFileReader(ListAudio[Count]);
                    Player.Init(AFR);
                    Player.Play();
                }
            }

        }

        private void LeftStep_Click(object sender, EventArgs e)
        {
            if (ListAudio != null && Count > 0 )
            {
                Player.Dispose();
                Count--;
                if (Count >= 0)
                {
                    AFR = new AudioFileReader(ListAudio[Count]);
                    Player.Init(AFR);
                    Player.Play();
                }
            }

        }

        private void VoiceLow_Click(object sender, EventArgs e)
        {
            sound++;
            try
            {
                sound = sound / 10F;
                Player.Volume = sound;
                label4.Text = sound.ToString();
            }
            catch
            {

            }
        }

        private void VoiceHigh_Click(object sender, EventArgs e)
        {
            try
            {
                sound = sound / 0.1F;
                Player.Volume = sound;
                label4.Text = sound.ToString();
            }
            catch
            {

            }
        }

        private void VoiceStop_Click(object sender, EventArgs e)
        {
            sound = 0;
            Player.Volume = sound;
            label4.Text = sound.ToString();
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            float Sound = (trackBar1.Value) / 10f;
            Player.Volume = Sound;
            label4.Text = (10 * Sound).ToString();
        }


    }
}
