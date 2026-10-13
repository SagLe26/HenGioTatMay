using System;

namespace ShutdownTimer.Helpers
{
    public static class ArgProcessor
    {
        public static string argMode;
        public static string argTime;
        public static string argAction = "Shutdown";
        public static string argCommand;
        public static string argPassword;
        public static bool argGraceful = false;
        public static bool argPreventSleep = true;
        public static bool argBackground = false;
        public static bool argNoSettings = false;
        public static bool argUseTimeOfDay = false;
        public static int argTimeH;
        public static int argTimeM;
        public static int argTimeS;
        public static TimeSpan argTimeTS;

        public static void ProcessArgs(string[] args)
        {
            ExceptionHandler.Log("Processing CLI args");
            ReadArgs(args);
            ExportTimeToInt();
            CalculateTimeSpan();
            ExceptionHandler.Log("CLI args processed");
        }

        private static void ReadArgs(string[] args)
        {
            ExceptionHandler.Log("Reading CLI args");

            for (var i = 0; i < args.Length; i++)
            {
                ExceptionHandler.Log("Arg " + i + " = " + args[i]);
            }

            // Read args and do some processing
            for (var i = 0; i < args.Length; i++)
            {
                switch (args[i])
                {
                    case "/SetTime":
                        if (i + 1 >= args.Length || args[i + 1].StartsWith("/")) { throw new ArgumentException("Thiếu giá trị sau /SetTime."); }
                        argTime = args[++i];
                        break;

                    case "/SetAction":
                        if (i + 1 >= args.Length || args[i + 1].StartsWith("/")) { throw new ArgumentException("Thiếu giá trị sau /SetAction."); }
                        argAction = args[++i];
                        break;

                    case "/SetCommand":
                        if (i + 1 >= args.Length) { throw new ArgumentException("Thiếu giá trị sau /SetCommand."); }
                        argCommand = args[++i];
                        break;

                    case "/SetMode":
                        if (i + 1 >= args.Length || args[i + 1].StartsWith("/")) { throw new ArgumentException("Thiếu giá trị sau /SetMode."); }
                        argMode = args[++i];
                        break;

                    case "/Graceful":
                        argGraceful = true;
                        break;

                    case "/AllowSleep":
                        argPreventSleep = false;
                        break;

                    case "/Background":
                        argBackground = true;
                        break;

                    case "/NoSettings":
                        argNoSettings = true;
                        break;

                    case "/TargetTimeOfDay":
                        argUseTimeOfDay = true;
                        break;

                    case "/SetPassword":
                        if (i + 1 >= args.Length) { throw new ArgumentException("Thiếu giá trị sau /SetPassword."); }
                        argPassword = args[++i];
                        break;
                }
            }

            ExceptionHandler.Log("Args read");
        }

        private static void ExportTimeToInt()
        {
            ExceptionHandler.Log("Parsing time argument");

            if (argTime != null)
            {
                if (!argTime.Contains(":"))
                {
                    // time in seconds
                    argTimeS = Convert.ToInt32(argTime);
                }
                else
                {
                    string[] splittedTimeArg = argTime.Split(':');
                    int count = splittedTimeArg.Length - 1; // Count number of colons
                    switch (count)
                    {
                        case 1:
                            // Assuming HH:mm
                            argTimeH = Convert.ToInt32(splittedTimeArg[0]);
                            argTimeM = Convert.ToInt32(splittedTimeArg[1]);
                            break;

                        case 2:
                            // Assuming HH:mm:ss
                            argTimeH = Convert.ToInt32(splittedTimeArg[0]);
                            argTimeM = Convert.ToInt32(splittedTimeArg[1]);
                            argTimeS = Convert.ToInt32(splittedTimeArg[2]);
                            break;

                        default:
                            throw new ArgumentException("Sai định dạng /SetTime. Hãy dùng số giây, giờ:phút hoặc giờ:phút:giây.");
                    }
                }

                if (argTimeH < 0 || argTimeM < 0 || argTimeS < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(argTime), "Thời gian không được là số âm.");
                }

                if (argUseTimeOfDay && (argTimeH > 23 || argTimeM > 59 || argTimeS > 59))
                {
                    throw new ArgumentOutOfRangeException(nameof(argTime), "Giờ trong ngày phải hợp lệ theo đồng hồ 24 giờ (00:00:00 đến 23:59:59).");
                }
            }

            ExceptionHandler.Log("Time argument parsed");
        }

        private static void CalculateTimeSpan()
        {
            ExceptionHandler.Log("Calculating TimeSpan");
            argTimeTS = Numerics.CalculateCountdownTimeSpan(argTimeH, argTimeM, argTimeS, argUseTimeOfDay);
        }
    }
}
