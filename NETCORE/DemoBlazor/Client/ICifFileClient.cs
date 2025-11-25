using DemoBlazor.Models;

namespace DemoBlazor.Client;

public interface ICifFileClient
{
    List<CifFile> LoadCifFiles();
    public void AddCifFile(AddCifFile newCifFile);
    public AddCifFile GetCifFileById(int id);
    public void UpdateCifFile(int id, AddCifFile updatedCifFile);
    public void DeleteCifFile(int id);
}