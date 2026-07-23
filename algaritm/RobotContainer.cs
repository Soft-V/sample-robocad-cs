using RobocadCs;

namespace Sample.Algaritm
{
    public static class RobotContainer
    {
        public static void Init()
        {
            GlobalHolder.Robot = new RobotAlgaritm(Constants.IsRealRobot);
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
