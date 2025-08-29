using Abm.Fhir.Uploader.Console.Settings;
using Hl7.Fhir.Model;
using Hl7.Fhir.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Task = System.Threading.Tasks.Task;
using FhirNavigator.FhirHttpClient;
using Hl7.Fhir.Rest;

namespace Abm.Fhir.Uploader.Console.Services;

public class FhirUploaderService(  
    ILogger<FhirUploaderService> logger,
    IOptions<FhirUploaderSettings> fhirUploaderSettings,
    IFhirHttpClientFactory fhirHttpClientFactory)
{
    public async Task Run()
    {
        logger.LogInformation("Running: {ApplicationName}", "File Uploader Service");
        
        var resourceFilePathList = Directory.GetFiles(fhirUploaderSettings.Value.FhirResourceSourceDirectory, "*.json");
        
        logger.LogInformation("Target FHIR Repository Code: {TargetFhirRepositoryCode}", fhirUploaderSettings.Value.TargetFhirRepositoryCode);
        logger.LogInformation("Resource Source Directory: {DirectoryPath}", fhirUploaderSettings.Value.FhirResourceSourceDirectory);
        logger.LogInformation("Found {Count} FHIR Resources to upload", resourceFilePathList.Length);
        
        foreach (string resourceFilePath in resourceFilePathList)
        {
            FileInfo fileInfo = new FileInfo(resourceFilePath);
            string resourceJson = await fileInfo.OpenText().ReadToEndAsync();
            
            // Create a parser
            var fhirJsonParser = new FhirJsonParser();
            
            // Parse the resource
            Resource fileResource = fhirJsonParser.Parse<Resource>(resourceJson);
            
            FhirClient fhirClient = fhirHttpClientFactory.CreateClient(fhirUploaderSettings.Value.TargetFhirRepositoryCode);

            if (fhirUploaderSettings.Value.UpdateMethod.Equals(UpdateMethodType.Update))
            {
                Resource? serverResource = await fhirClient.UpdateAsync(fileResource, versionAware: false);
                ArgumentNullException.ThrowIfNull(serverResource);
                logger.LogInformation("Updated: {ResourceName}/{ResourceId}: to Version ID: {VersionId}", serverResource.TypeName, serverResource.Id, serverResource.Meta.VersionId);
            }
            
            if (fhirUploaderSettings.Value.UpdateMethod.Equals(UpdateMethodType.Create))
            {
                Resource? serverResource = await fhirClient.CreateAsync(fileResource);
                ArgumentNullException.ThrowIfNull(serverResource);
                logger.LogInformation("Created: {ResourceName}/{ResourceId}: to Version ID: {VersionId}", serverResource.TypeName, serverResource.Id, serverResource.Meta.VersionId);
            }
            
            if (fhirUploaderSettings.Value.UpdateMethod.Equals(UpdateMethodType.Delete))
            {
                await fhirClient.DeleteAsync(fileResource);
                logger.LogInformation("Deleted: {ResourceName}/{ResourceId}", fileResource.TypeName, fileResource.Id);
            }
            
        }
    }
}