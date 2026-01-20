using System;
using System.Threading;

namespace Code.Delegateee
{
    // Khai báo delegate
    public delegate void TimeChangedHandler(DateTime currentTime);

    // Lớp Clock phát sinh sự kiện
    class Clock
    {
        // Khai báo event
        public event TimeChangedHandler OnTimeChanged;

        public void Start()
        {
            while (true)
            {
                DateTime now = DateTime.Now;

                // Phát sinh sự kiện
                OnTimeChanged?.Invoke(now);

                Thread.Sleep(1000); // chờ 1 giây
            }
        }
    }

    class DigitalDisplay
    {
        public void ShowTime(DateTime time)
        {
            Console.Clear();
            Console.WriteLine("DONG HO DIEN TU");
            Console.WriteLine("================");
            Console.WriteLine(time.ToString("HH:mm:ss"));
        }
    }

    class DigitalClock
    {
        public static void Run()
        {
            Clock clock = new Clock();
            DigitalDisplay display = new DigitalDisplay();

            // Đăng ký sự kiện
            clock.OnTimeChanged += display.ShowTime;

            clock.Start();
        }
    }
}