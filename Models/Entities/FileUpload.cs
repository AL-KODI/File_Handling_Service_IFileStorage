namespace File_Upload_Service_Project.Models.Entities
{
    public class FileUpload
    {
        public int Id { get; set; }                // Primary key (by convention)
        public string FileName { get; set; }       
        public string FilePath { get; set; }

        public string Type { get; set; }   
        public long Size { get; set; }            
        public DateTime UploadedOn { get; set; }   
    }
}
