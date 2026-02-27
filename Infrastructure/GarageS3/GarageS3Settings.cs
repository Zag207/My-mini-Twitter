using Amazon.Runtime;

namespace Infrastructure;

public class GarageS3Settings
{
    public string ServiceURL { get; set; } = null!;
    public string Region { get; set; } = "garage";
    public bool ForcePathStyle { get; set;} = true;
    public string BucketName { get; set; } = null!;
    public AwsCredentials? Credentials { get; set; }
    public int PresignedUrlDefaultLiveTimeDays { get; set; }

    public class AwsCredentials
    {
        public string AccessKey { get; set; } = null!;
        public string SecretKey { get; set; } = null!;
    }
}