using System;
using System.Threading;

namespace Sample.Algaritm
{
    internal static class Launcher
    {
        private static volatile bool _running = true;

        private static void Main(string[] args)
        {
            // On the real robot OpenCvSharp needs its native libraries. When the
            // RobocadCs runtime package for your platform is restored they are
            // resolved automatically; if you ship OpenCV yourself, point to it here.
            if (Constants.IsRealRobot)
            {
                // e.g. set OPENCV_DIR / LD_LIBRARY_PATH before launch if needed
            }

            // Stop the robot cleanly on Ctrl+C and on process exit (mirrors the
            // shutdown hook in the Java sample).
            Console.CancelKeyPress += (_, e) => { e.Cancel = true; _running = false; };
            AppDomain.CurrentDomain.ProcessExit += (_, _) => RobotContainer.Stop();

            RobotContainer.Init();

            // Wait a bit so robocad initializes.
            Thread.Sleep(100);

            GlobalHolder.Program.Initialize();

            while (_running)
            {
                try
                {
                    GlobalHolder.Program.Execute();
                    GlobalHolder.Wrapper.Periodic();

                    Thread.Sleep(Constants.MainLoopDelay);
                }
                catch (Exception)
                {
                    // handle errors if needed
                }
            }

            // Ctrl+C path: exit the loop and let ProcessExit run Stop() once.
        }
    }
}
