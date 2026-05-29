using System;
using System.Collections.Generic;
using System.Text;

namespace OandaClient.Model;

internal static class Security
{
    private static string apiToken = "90deb5a929e382e757addafec2e37b6b-5bc5012291a7d6cf5921b2cde2481948";
    private static string practiceUrl = "https://stream-fxpractice.oanda.com";
    
    public static string ApiToken {  get { return apiToken; } }
    public static string PracticeUrl { get { return practiceUrl; } }
}
