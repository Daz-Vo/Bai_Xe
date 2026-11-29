using System;
using System.Collections.Generic;
using System.Drawing;
using System.Management;
using System.Threading;
using System.Threading.Tasks;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace app_tram.Services
{
    public class RtspCameraService : IDisposable
    {
        private VideoCapture? _capture;
        private CancellationTokenSource? _cancellationTokenSource;
        private Task? _captureTask;

        public bool IsRunning => _cancellationTokenSource != null && !_cancellationTokenSource.IsCancellationRequested;

        public event Action<Bitmap>? FrameReady;

        public string[] GetDeviceNames()
        {
            var wmiNames = new List<string>();
            try
            {
                using var searcher = new ManagementObjectSearcher(
                    "SELECT Name FROM Win32_PnPEntity WHERE (PNPClass = 'Camera' OR PNPClass = 'Image')");
                foreach (ManagementObject obj in searcher.Get())
                {
                    string name = obj["Name"]?.ToString() ?? "Unknown Camera";
                    wmiNames.Add(name);
                }
            }
            catch { }

            var result = new List<string>();
            int wmiIdx = 0;
            for (int i = 0; i < 5; i++)
            {
                try
                {
                    using var cap = new VideoCapture(i);
                    if (cap.IsOpened())
                    {
                        string name = wmiIdx < wmiNames.Count
                            ? wmiNames[wmiIdx]
                            : $"Webcam {i}";
                        result.Add(name);
                        wmiIdx++;
                    }
                    else
                    {
                        break;
                    }
                }
                catch
                {
                    break;
                }
            }
            return result.ToArray();
        }

        public void Start(string url, int deviceIndex = 0)
        {
            Stop();
            _cancellationTokenSource = new CancellationTokenSource();

            if (!string.IsNullOrWhiteSpace(url))
            {
                _capture = new VideoCapture(url);
            }
            else
            {
                _capture = new VideoCapture(deviceIndex);
                try
                {
                    // Đặt độ phân giải chuẩn 1280x720 (16:9) để tận dụng camera góc rộng, hình ảnh rõ nét và không bị viền đen
                    _capture.Set(VideoCaptureProperties.FrameWidth, 1280);
                    _capture.Set(VideoCaptureProperties.FrameHeight, 720);
                }
                catch { }
            }

            if (_capture.IsOpened())
            {
                _captureTask = Task.Run(() => CaptureLoop(_cancellationTokenSource.Token));
            }
        }

        private void CaptureLoop(CancellationToken token)
        {
            using var frame = new Mat();
            while (!token.IsCancellationRequested && _capture != null && _capture.IsOpened())
            {
                if (_capture.Read(frame) && !frame.Empty())
                {
                    var bitmap = BitmapConverter.ToBitmap(frame);
                    FrameReady?.Invoke(bitmap);
                }
                else
                {
                    Thread.Sleep(10);
                }
            }
        }

        public void Stop()
        {
            if (_cancellationTokenSource != null)
            {
                _cancellationTokenSource.Cancel();
                _captureTask?.Wait(1000);
                _cancellationTokenSource.Dispose();
                _cancellationTokenSource = null;
            }

            if (_capture != null)
            {
                _capture.Release();
                _capture.Dispose();
                _capture = null;
            }
        }

        public void Dispose()
        {
            Stop();
        }
    }
}
