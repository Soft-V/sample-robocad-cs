using RobocadCs;

namespace Sample.Studica
{
    public static class RobotContainer
    {
        public static void Init()
        {
            GlobalHolder.Robot = new RobotVMXTitan(Constants.IsRealRobot);
            GlobalHolder.Wrapper = new RobotWrapper();
            GlobalHolder.Program = new Program();
            if (Constants.EnableShufflecad)
            {
                GlobalHolder.Dashboard = new Shufflecad(GlobalHolder.Robot);
                GlobalHolder.InitVariables();
            }
        }

        public static void Stop()
        {
            GlobalHolder.Program?.End();
            GlobalHolder.Dashboard?.Stop();
            GlobalHolder.Robot?.Stop();
        }
    }
}
