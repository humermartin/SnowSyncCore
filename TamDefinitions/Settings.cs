using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace TamDefinitions
{
    public class Settings
    {
        static public String FileUploadRootPath()
        {
            return TamDefinitions.Properties.Settings.Default.FileUploadRootPath;
        }

        static public List<int> PfeifferGeraetTypIdSubordinates()
        {
            List<int> geraetTyps = new List<int>();

            String ids = TamDefinitions.Properties.Settings.Default.PfeifferGeraetTypIdSubordinates;
            Match match = Regex.Match(ids, "([0-9]+)[, ]*");
            while (match.Success)
            {
                geraetTyps.Add(Int32.Parse(match.Groups[1].Value));
                match = match.NextMatch();
            }
            return geraetTyps;
        }
    }
}
