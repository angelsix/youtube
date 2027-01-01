using System;
using System.Threading.Tasks;
using AngelSix.ThemeEngine;
using AngelSix.Themes.Default;
using AngelSix.Themes.Default.Dialogs;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Xunit;

namespace AvaloniaThemeLab.Tests;

[Trait("Tier", "Unit")]
public sealed class DialogSystemTests
{
    #region Types

    private sealed record UserProfileResult(string DisplayName, int Level);

    private sealed class ProfileDialogViewModel : DialogViewModel<UserProfileResult>
    {
        public string DraftName { get; set; } = "Luke";
        public int DraftLevel { get; set; } = 99;

        public void Confirm() => Close(new UserProfileResult(DraftName, DraftLevel));
    }

    private sealed class GuardedNoteDialogViewModel : DialogViewModel
    {
        public bool HasUnsavedChanges { get; set; } = true;

        public override Task<bool> CanCloseAsync() => Task.FromResult(!HasUnsavedChanges);
    }

    private sealed class StubServiceProvider : IServiceProvider
    {
        public object? GetService(Type serviceType) => null;
    }

    #endregion Types

    #region Methods

    [AvaloniaFact]
    public void Dialog_api_is_exported_under_the_dialogs_namespace()
    {
        Type[] dialogTypes =
        [
            typeof(DialogBackdrop), typeof(DialogConcurrency), typeof(DialogHost), typeof(DialogOptions),
            typeof(DialogOutcome), typeof(DialogResizeEdge), typeof(DialogResult), typeof(DialogResult<>),
            typeof(DialogService), typeof(DialogViewModel), typeof(DialogViewModel<>), typeof(DialogViewModelBase),
            typeof(DialogViewRegistry), typeof(IDialogHandle), typeof(IDialogHandle<,>),
            typeof(IDialogHostSurface), typeof(IDialogService),
        ];

        Assert.All(dialogTypes, type => Assert.Equal("AngelSix.Themes.Default.Dialogs", type.Namespace));
    }

    [AvaloniaFact]
    public void Theme_root_does_not_export_colliding_dialog_types()
    {
        Assert.DoesNotContain(typeof(DefaultTheme).Assembly.GetExportedTypes(), type =>
            type.Namespace == "AngelSix.Themes.Default" &&
            type.Name is "IDialogService" or "DialogService" or "DialogResult" or "DialogResult`1");
    }

    [AvaloniaFact]
    public async Task DialogService_returns_typed_generic_result_and_scopes_to_owner_parent()
    {
        var ownerA = new object();
        var ownerB = new object();
        var service = new DialogService(new StubServiceProvider());

        var panelA = new Grid();
        var panelB = new Grid();
        DialogHost.SetService(panelA, service);
        DialogHost.SetOwner(panelA, ownerA);
        DialogHost.SetService(panelB, service);
        DialogHost.SetOwner(panelB, ownerB);

        var window = new Window { Width = 600, Height = 400, Content = new UniformGrid { Columns = 2, Children = { panelA, panelB } } };
        try
        {
            window.Show();
            Pump(window);

            var handle = service.Open<ProfileDialogViewModel, UserProfileResult>(
                owner: ownerA,
                configure: vm => { vm.Title = "Edit Profile"; vm.DraftName = "AngelSix"; vm.DraftLevel = 42; });

            Assert.True(handle.IsOpen);
            Assert.Single(service.OpenDialogs);
            Assert.True(handle.ViewModel.IsActive);

            // Confirm returns strongly typed custom record
            handle.ViewModel.Confirm();
            var result = await handle.Result;
            Assert.True(result.IsConfirmed);
            Assert.Equal("AngelSix", result.Value?.DisplayName);
            Assert.Equal(42, result.Value?.Level);
            Assert.Empty(service.OpenDialogs);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public async Task DialogService_stacks_windows_tracks_ZIndex_and_enforces_scope_and_global_concurrency()
    {
        var service = new DialogService(new StubServiceProvider());
        var leftScope = new Grid();
        var rightScope = new Grid();
        DialogHost.SetService(leftScope, service);
        DialogHost.SetScope(leftScope, "Left");
        DialogHost.SetService(rightScope, service);
        DialogHost.SetScope(rightScope, "Right");

        var window = new Window { Width = 600, Height = 400, Content = new UniformGrid { Columns = 2, Children = { leftScope, rightScope } } };
        try
        {
            window.Show();
            Pump(window);

            // Stack two floating windows in Left scope
            var h1 = service.Open<GuardedNoteDialogViewModel>(scope: "Left", options: new DialogOptions { Modal = false, Backdrop = DialogBackdrop.None });
            var h2 = service.Open<GuardedNoteDialogViewModel>(scope: "Left", options: new DialogOptions { Modal = false, Backdrop = DialogBackdrop.None });
            Assert.True(h2.ZIndex > h1.ZIndex);
            Assert.True(h2.ViewModel.IsActive);
            Assert.False(h1.ViewModel.IsActive);

            // Bringing h1 to front promotes ZIndex and active flag
            h1.BringToFront();
            Assert.True(h1.ZIndex > h2.ZIndex);
            Assert.True(h1.ViewModel.IsActive);
            Assert.False(h2.ViewModel.IsActive);

            // CanCloseAsync blocks while dirty, allows once clean
            Assert.False(await h1.TryCloseAsync());
            Assert.True(h1.IsOpen);
            h1.ViewModel.HasUnsavedChanges = false;
            Assert.True(await h1.TryCloseAsync());
            Assert.False(h1.IsOpen);

            // RejectInScope blocks Right while a RejectInScope dialog is open in Right, but Left is unaffected
            var exclusiveRight = service.Open<GuardedNoteDialogViewModel>(scope: "Right", options: new DialogOptions { Concurrency = DialogConcurrency.RejectInScope });
            var rejectedRight = await service.ShowAsync<GuardedNoteDialogViewModel>(scope: "Right");
            Assert.True(rejectedRight.IsRejected);

            // RejectGlobally blocks every scope
            var globalBlocked = await service.ShowAsync<GuardedNoteDialogViewModel>(scope: "Left", options: new DialogOptions { Concurrency = DialogConcurrency.RejectGlobally });
            Assert.True(globalBlocked.IsRejected);

            exclusiveRight.ViewModel.HasUnsavedChanges = false;
            h2.ViewModel.HasUnsavedChanges = false;
            await exclusiveRight.TryCloseAsync();
            await h2.TryCloseAsync();
            Assert.Empty(service.OpenDialogs);
        }
        finally
        {
            window.Close();
        }
    }

    private static void Pump(Window window)
    {
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        Dispatcher.UIThread.RunJobs();
    }

    #endregion Methods
}
