namespace CIFService.Common.Model
{
    public enum SendMailStartus
    {
        Success = 1,
        EmailFileNotFound = 2,
        EmailFileDirectoryNotFound = 3,
        CanNotReadEmailFile = 4,
        EmailIsRequiered = 5,
        SmtpServerNotFound = 6
    }
}
