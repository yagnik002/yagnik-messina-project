namespace Rishvi.Modules.Core.Helpers;

/// <summary>
/// This class is used to send the text to the FTP server.
/// </summary>
public static class SendFtpHelper
{
    /// <summary>
    /// Uploads the text to the FTP server.
    /// </summary>
    /// <param name="text"></param>
    /// <param name="toUri"></param>
    /// <param name="ftpSettings"></param>
    /// <returns></returns>
    public static string UploadFtp(string text, string toUri, FtpSettings ftpSettings)
    {
        //Get the object used to communicate with the server.
        FtpWebRequest request = (FtpWebRequest)WebRequest.Create(toUri);

        request.Method = WebRequestMethods.Ftp.UploadFile;
        request.EnableSsl = false;
        request.UsePassive = true;
        request.KeepAlive = true;
        request.UseBinary = true;

        // Get network credentials.
        request.Credentials = new NetworkCredential(ftpSettings.FtpUser, ftpSettings.FtpPassword);

        // Write the text's bytes into the request stream.
        request.ContentLength = text.Length;
        using (Stream requestStream = request.GetRequestStream())
        {
            byte[] bytes = Encoding.UTF8.GetBytes(text);
            requestStream.Write(bytes, 0, text.Length);
            requestStream.Close();
        }

        return "";
    }
}
