using System;
using System.Text.RegularExpressions;

namespace LogProcessing
{
  class LogParser
  {

    private readonly string validLineRegexPattern;
     private readonly string splitLineRegexPattern;
 private readonly string quotedPasswordRegexPattern;
       private readonly string endOfLineRegexPattern;
 private readonly string weakPasswordRegexPattern;

 public bool IsValidLine(string text)
{
    return Regex.IsMatch(text, @"^\[(TRC|DBG|INF|WRN|ERR|FTL)\]");
}


    public string[] SplitLogLine(string text)
    {
      return Regex.Split(text,@"<\*\*\*>|<===>|<\^\*>");
    }

    public int CountQuotedPasswords(string lines)
    {

      return Regex.Matches(lines,"\"[^\"]*passwors[^\"]*\"",RegexOptions.IgnoreCase).Count;
      
    }

    public string RemoveEndOfLineText(string line)
    {
      return Regex.Replace(line,@"end-of-line\d+","");
    }

  public string[] ListLinesWithPasswords(string[] lines)
{
    string[] result = new string[lines.Length];
    string weakPasswordPattern = @"password[a-zA-Z0-9]*";

    for (int i = 0; i < lines.Length; i++)
    {
        Match match = Regex.Match(lines[i], weakPasswordPattern, RegexOptions.IgnoreCase);

        if (match.Success)
        {
            // Prefix the detected weak password
            result[i] = match.Value + " " + lines[i];
        }
        else
        {
            // Prefix with -------- if no weak password found
            result[i] = "-------- " + lines[i];
        }
    }

    return result;
}


    
  }
}