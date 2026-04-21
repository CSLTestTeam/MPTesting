using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Microsoft.Playwright.MSTest;

namespace PlaywrightTests.Pages;

public class ReviewAndSubmitPage
{
    private readonly Microsoft.Playwright.IPage _page;

    public ReviewAndSubmitPage(Microsoft.Playwright.IPage page)
    {
        _page = page;
    }

    //Selectors
    public ILocator SubmitButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button[type='button'].btn-filled-white:has(span.btn-label:has-text('Complete'))");
    public ILocator ReviewAndSubmitLink => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.Locator("button:has-text('Review & submit')");
    public ILocator CAFAttestationCheckbox => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Accept and Submit" });
    public ILocator SubmitConfirmation => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new () { Name = "Submit Application" });
    public ILocator ISAConfirmation => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Accept" });
    public ILocator UploadDocumentButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Upload a document" });
    public ILocator ChooseFileButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Choose File" });
    public ILocator FileTypeSelector => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Please select " });
    public ILocator UploadButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByTestId("modal-content").GetByRole(AriaRole.Button, new() { Name = "Upload" });
    public ILocator SaveAsDraftButton => _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Button, new() { Name = "Save as Draft" });

    public async Task ClickISAConfirmation()
    {
        await ISAConfirmation.ClickAsync();
    }

    public async Task UploadDocument(string filePath)
    {
        await UploadDocumentButton.ClickAsync();
        await SelectFileType("W8 BEN");

        var fullPath = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", filePath)
        );

        if (!File.Exists(fullPath))
            throw new FileNotFoundException($"Upload file not found: {fullPath}");

        var fileChooser = await _page.RunAndWaitForFileChooserAsync(async () =>
        {
            await ChooseFileButton.ClickAsync();
        });

        await fileChooser.SetFilesAsync(fullPath);
        await UploadButton.ClickAsync();
    }

    public async Task SaveAsDraft()
    {
        await SaveAsDraftButton.ClickAsync();
    }

    public async Task SelectFileType(string fileType)
    {
        await FileTypeSelector.ClickAsync();
        await _page.Locator("iframe[title=\"IFRAME_ONBOARDING\"]").ContentFrame.GetByRole(AriaRole.Listbox).GetByRole(AriaRole.Option, new() { Name = fileType, Exact = true }).ClickAsync();
    }
}