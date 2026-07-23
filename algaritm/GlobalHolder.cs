using RobocadCs;

namespace Sample.Algaritm
{
    public static class GlobalHolder
    {
        public static RobotAlgaritm Robot;
        public static Shufflecad Dashboard;
        public static RobotWrapper Wrapper;
        public static Program Program;

        // Shufflecad variables
        public static ShuffleVariable SvIrSensor;
        public static ShuffleVariable SvUsSensor;
        public static ShuffleVariable SvServoMotor;
        public static CameraVariable CvDefaultCamera;

        public static void InitVariables()
        {
            SvIrSensor = Dashboard.AddVar(new ShuffleVariable("ir sens", ShuffleVariable.FloatType, ShuffleVariable.OutVar));
            SvUsSensor = Dashboard.AddVar(new ShuffleVariable("us sens", ShuffleVariable.FloatType, ShuffleVariable.OutVar));
            SvServoMotor = Dashboard.AddVar(new ShuffleVariable("servo m", ShuffleVariable.SliderType, ShuffleVariable.InVar));
            CvDefaultCamera = Dashboard.AddVar(new CameraVariable("default"));
        }
    }
}
