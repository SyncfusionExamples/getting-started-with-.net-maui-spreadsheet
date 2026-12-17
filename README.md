# Getting started with .NET MAUI Spreadsheet Editor

This example describes how to get started with the Syncfusion .NET MAUI Spreadsheet (SfSpreadsheet) control in a .NET MAUI platform.

## Sample

```xaml
<ContentPage.BindingContext>
    <local:GettingStartedViewModel />
</ContentPage.BindingContext>

<spreadsheet:SfSpreadsheet
    x:Name="spreadsheet"
    FrozenRows="{Binding FrozenRows}"
    FrozenColumns="{Binding FrozenColumns}" />
```

Populate the spreadsheet with data after initialization:

```csharp
private async void OnSpreadsheetInitialized(object? sender, EventArgs e)
{
    object?[][] data =
    {
        new object?[] { "ID", "Name", "Department" },
        new object?[] { 101, "John", "Development" },
        new object?[] { 102, "David", "Testing" },
    };

    await spreadsheet.SetRangeValuesAsync("A1:C3", data);
}
```

## Requirements to run the demo

To run the demo, refer to [System Requirements for .NET MAUI](https://help.syncfusion.com/maui/system-requirements).

## Troubleshooting

### Path too long exception

If you are facing a path too long exception while building this example project, close Visual Studio, rename the repository to a shorter name, and rebuild the project.

## License

Syncfusion® has no liability for any damage or consequence that may arise from using or viewing the samples. The samples are for demonstrative purposes. If you choose to use or access the samples, you agree to not hold Syncfusion® liable, in any form, for any damage related to use, for accessing, or viewing the samples. By accessing, viewing, or seeing the samples, you acknowledge and agree Syncfusion®'s samples will not allow you seek injunctive relief in any form for any claim related to the sample. If you do not agree to this, do not view, access, utilize, or otherwise do anything with Syncfusion®'s samples.
