using AForge.Video;
using AForge.Video.DirectShow;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChoigoPayrollSystem
{
    public class Camera
    {
        public FilterInfoCollection Devices { get; private set; }
        public VideoCaptureDevice VideoSource { get; private set; }
        public Bitmap CurrentFrame { get; private set; }
        private readonly object _frameLock = new object();
        public event Action<Bitmap> FrameUpdated; // event to send frame to Form

        private bool _isStopping = false;

        public Camera()
        {
            Devices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
        }

        public void Start(int deviceIndex)
        {
            VideoSource = new VideoCaptureDevice(Devices[deviceIndex].MonikerString);
            VideoSource.NewFrame += OnNewFrame;
            VideoSource.Start();
        }

        public async void Stop()
        {
            try
            {
                _isStopping = true;

                var source = VideoSource;
                if (source != null && source.IsRunning)
                {
                    source.NewFrame -= OnNewFrame;
                    source.SignalToStop();

                    await Task.Run(() =>
                    {
                        try { source.WaitForStop(); }
                        catch { }
                    });
                }

                VideoSource = null;

                CurrentFrame?.Dispose();
                CurrentFrame = null;
            }
            catch (Exception ex)
            {

            }
            finally
            {
                _isStopping = false;
            }
        }

        private void OnNewFrame(object sender, NewFrameEventArgs e)
        {
            try
            {
                Bitmap frameCopy = null;

                lock (_frameLock)
                {
                    // Replace old frame without disposing the one AForge is using
                    CurrentFrame = (Bitmap)e.Frame.Clone();
                    CurrentFrame.RotateFlip(RotateFlipType.RotateNoneFlipX);

                    // Create a copy for UI subscribers
                    frameCopy = (Bitmap)CurrentFrame.Clone();
                }

                FrameUpdated?.Invoke(frameCopy);
            }
            catch { }
        }
    }
}
