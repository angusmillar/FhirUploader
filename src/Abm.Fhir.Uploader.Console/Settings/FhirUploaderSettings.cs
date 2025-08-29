namespace Abm.Fhir.Uploader.Console.Settings;

public class FhirUploaderSettings
{
    public const string SectionName = "FhirUploader";
    
    public required string TargetFhirRepositoryCode { get; set; }
    public required string FhirResourceSourceDirectory { get; set; }
    public required UpdateMethodType UpdateMethod { get; set; }     
}