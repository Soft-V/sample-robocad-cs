using OpenCvSharp;
using Sample.Algaritm.Other;

namespace Sample.Algaritm
{
    public class RobotWrapper
    {
        public float GetIr() => RobotExtensions.GetAnalog(GlobalHolder.Robot, Constants.SharpPort);

        public float GetUs() => RobotExtensions.GetUltrasound(GlobalHolder.Robot, Constants.SonicPort);

        public void SetLeftMotorSpeed(float speed) =>
            RobotExtensions.SetMotorSpeed(GlobalHolder.Robot, Constants.LeftMotorPort, speed);

        public void SetRightMotorSpeed(float speed) =>
            RobotExtensions.SetMotorSpeed(GlobalHolder.Robot, Constants.RightMotorPort, speed);

        public float GetLeftMotorEnc() => RobotExtensions.GetMotorEnc(GlobalHolder.Robot, Constants.LeftMotorPort);

        public float GetRightMotorEnc() => RobotExtensions.GetMotorEnc(GlobalHolder.Robot, Constants.RightMotorPort);

        public float GetYaw() => GlobalHolder.Robot.Yaw;

        public void SetServoAngle(float angle) => GlobalHolder.Robot.SetAngleServo(angle, Constants.ServoMotorPort);

        public Mat GetCameraImage() => GlobalHolder.Robot.CameraImage;

        // Runs once every robot loop.
        public void Periodic()
        {
            // Push sensor readings to the dashboard.
            GlobalHolder.SvIrSensor.SetFloat(GetIr());
            GlobalHolder.SvUsSensor.SetFloat(GetUs());

            // Pull the servo angle from the dashboard slider.
            SetServoAngle(GlobalHolder.SvServoMotor.GetFloat());

            // Push the camera frame to the dashboard (skip if there is no frame).
            using Mat frame = GetCameraImage();
            if (frame != null && !frame.Empty())
                GlobalHolder.CvDefaultCamera.SetMat(frame);
        }
    }
}
