using DemoBlazor.Models;

namespace DemoBlazor.Client;

public class CifFileClient : ICifFileClient
{
    private readonly IFileClient _fileClient;
    private readonly List<CifFile> cifFiles;

    public CifFileClient(IFileClient fileClient)
    {
        //cifFiles = new List<CifFile>
        //{
        //    new CifFile { Id = 1, FileName = "example1.cif", Description = "Sample CIF file 1", UploadDate = DateTime.Now.AddDays(-10), ModifiedDate = DateTime.Now.AddDays(-5), Keywords = "sample, test" },
        //    new CifFile { Id = 2, FileName = "example2.cif", Description = "Sample CIF file 2", UploadDate = DateTime.Now.AddDays(-8), ModifiedDate = DateTime.Now.AddDays(-3), Keywords = "example, demo" },
        //    new CifFile { Id = 3, FileName = "example3.cif", Description = "Sample CIF file 3", UploadDate = DateTime.Now.AddDays(-6), ModifiedDate = DateTime.Now.AddDays(-1), Keywords = "data, cif" }
        //};
        cifFiles = new List<CifFile>();
        _fileClient = fileClient;
    }

    public List<CifFile> LoadCifFiles()
    {
        return cifFiles;
    }

    public void AddCifFile(AddCifFile newCifFile)
    {
        var cifFile = new CifFile
        {
            Id = cifFiles.Count + 1,
            FileName = newCifFile.FileName,
            Description = newCifFile.Description,
            Keywords = newCifFile.Keywords,
            UploadDate = DateTime.Now,
            ModifiedDate = DateTime.Now,
            FilePath = newCifFile.FilePath
        };

        cifFiles.Add(cifFile);
    }

    public AddCifFile GetCifFileById(int id)
    {
        var cifFile = cifFiles.FirstOrDefault(cf => cf.Id == id);
        if (cifFile == null)
        {
            return null;
        }

        return new AddCifFile
        {
            FileName = cifFile.FileName,
            Description = cifFile.Description,
            Keywords = cifFile.Keywords,
            FilePath = cifFile.FilePath
        };
    }

    public void UpdateCifFile(int id, AddCifFile updatedCifFile)
    {
        var cifFile = cifFiles.FirstOrDefault(cf => cf.Id == id);
        if (cifFile != null)
        {
            cifFile.FileName = updatedCifFile.FileName;
            cifFile.Description = updatedCifFile.Description;
            cifFile.Keywords = updatedCifFile.Keywords;
            cifFile.ModifiedDate = DateTime.Now;
            cifFile.FilePath = updatedCifFile.FilePath;
        }
    }

    public void DeleteCifFile(int id)
    {
        var cifFile = cifFiles.FirstOrDefault(cf => cf.Id == id);
        if (cifFile != null)
        {
            //delete the physical file
            _fileClient.DeleteFile(cifFile.FilePath);
            cifFiles.Remove(cifFile);
        }
    }

}
