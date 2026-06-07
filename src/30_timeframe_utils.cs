using System;
using cAlgo.API;

namespace cAlgo.Indicators;

public static class WbrtTf
{
    public static string Short(TimeFrame tf)
    {
        string s = tf.ToString();

        if (s == "Minute")
            return "M1";

        if (s.StartsWith("Minute"))
            return "M" + s.Replace("Minute", "");

        if (s == "Hour")
            return "H1";

        if (s.StartsWith("Hour"))
            return "H" + s.Replace("Hour", "");

        if (s == "Daily")
            return "D1";

        if (s == "Weekly")
            return "W1";

        if (s == "Monthly")
            return "MN";

        return s;
    }

    public static int Seconds(TimeFrame tf)
    {
        string s = Short(tf);

        if (s.StartsWith("M") && int.TryParse(s.Substring(1), out int m))
            return m * 60;

        if (s.StartsWith("H") && int.TryParse(s.Substring(1), out int h))
            return h * 3600;

        if (s == "D1")
            return 86400;

        if (s == "W1")
            return 604800;

        if (s == "MN")
            return 2592000;

        return 300;
    }
}
