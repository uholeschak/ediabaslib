namespace BMW.Rheingold.CoreFramework.PdfTemplateCreator
{
    public interface IPdfTemplateCreator
    {
        string GenerateAndSaveDocument(string targetDirectory = null);
    }
}
