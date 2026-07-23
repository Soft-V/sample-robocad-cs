using RobocadCs;

namespace Sample.Algaritm.Other
{
    // Maps generic port numbers used throughout the sample to the concrete
    // RobotAlgaritm getters/setters, so the rest of the code is not tied to a
    // specific channel numbering.
    public static class RobotExtensions
    {
        public static float GetAnalog(RobotAlgaritm robot, int port)
        {
            switch (port)
            {
                case 1: return robot.Analog1;
                case 2: return robot.Analog2;
                case 3: return robot.Analog3;
                case 4: return robot.Analog4;
                case 5: return robot.Analog5;
                case 6: return robot.Analog6;
                case 7: return robot.Analog7;
                case 8: return robot.Analog8;
                default: return 0;
            }
        }

        public static float GetUltrasound(RobotAlgaritm robot, int port)
        {
            switch (port)
            {
                case 1: return robot.Us1;
                case 2: return robot.Us2;
                case 3: return robot.Us3;
                case 4: return robot.Us4;
                default: return 0;
            }
        }

        public static void SetMotorSpeed(RobotAlgaritm robot, int port, float speed)
        {
            switch (port)
            {
                case 0: robot.MotorSpeed0 = speed; break;
                case 1: robot.MotorSpeed1 = speed; break;
                case 2: robot.MotorSpeed2 = speed; break;
                case 3: robot.MotorSpeed3 = speed; break;
            }
        }

        public static float GetMotorEnc(RobotAlgaritm robot, int port)
        {
            switch (port)
            {
                case 0: return robot.MotorEnc0;
                case 1: return robot.MotorEnc1;
                case 2: return robot.MotorEnc2;
                case 3: return robot.MotorEnc3;
                default: return 0;
            }
        }
    }
}
