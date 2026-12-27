using AethertekUI;
using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace Krangler.Windows;

public sealed class SetupWizardWindow : Window
{
    private readonly AethertekUI.Dalamud.MaterialWindowMotion windowMotion = new();
    private bool backdropColorPushed;
    private readonly AethertekUI.Dalamud.MaterialWindowLock movementLock = new();
    private sealed class WizardDraft
    {
        public bool Enabled { get; init; }
        public bool KrangleNames { get; init; }
        public bool KrangleChat { get; init; }
        public bool KrangleRaces { get; init; }
        public bool KrangleGenders { get; init; }
        public bool KrangleAppearance { get; init; }
        public bool SkipSelfKrangling { get; init; }
        public string CustomSelfDisplayName { get; init; } = string.Empty;
        public bool DtrBarEnabled { get; init; }
        public int DtrBarMode { get; init; }

        public static WizardDraft From(Configuration configuration)
            => new()
            {
                Enabled = configuration.Enabled,
                KrangleNames = configuration.KrangleNames,
                KrangleChat = configuration.KrangleChat,
                KrangleRaces = configuration.KrangleRaces,
                KrangleGenders = configuration.KrangleGenders,
                KrangleAppearance = configuration.KrangleAppearance,
                SkipSelfKrangling = configuration.SkipSelfKrangling,
                CustomSelfDisplayName = configuration.CustomSelfDisplayName ?? string.Empty,
                DtrBarEnabled = configuration.DtrBarEnabled,
                DtrBarMode = configuration.DtrBarMode,
            };

        public WizardDraft With(
            bool? enabled = null,
            bool? krangleNames = null,
            bool? krangleChat = null,
            bool? krangleRaces = null,
            bool? krangleGenders = null,
            bool? krangleAppearance = null,
            bool? skipSelfKrangling = null,
            string? customSelfDisplayName = null,
            bool? dtrBarEnabled = null,
            int? dtrBarMode = null)
            => new()
            {
                Enabled = enabled ?? Enabled,
                KrangleNames = krangleNames ?? KrangleNames,
                KrangleChat = krangleChat ?? KrangleChat,
                KrangleRaces = krangleRaces ?? KrangleRaces,
                KrangleGenders = krangleGenders ?? KrangleGenders,
                KrangleAppearance = krangleAppearance ?? KrangleAppearance,
                SkipSelfKrangling = skipSelfKrangling ?? SkipSelfKrangling,
                CustomSelfDisplayName = customSelfDisplayName ?? CustomSelfDisplayName,
                DtrBarEnabled = dtrBarEnabled ?? DtrBarEnabled,
                DtrBarMode = dtrBarMode ?? DtrBarMode,
            };
    }

    private readonly Plugin plugin;
    private WizardDraft? draft;
    private int step;

    public SetupWizardWindow(Plugin plugin)
        : base("Krangler Setup###KranglerSetupWizard")
    {
        this.plugin = plugin;
        Flags = ImGuiWindowFlags.NoCollapse | ImGuiWindowFlags.AlwaysAutoResize;
        Size = new Vector2(520, 0);
        SizeCondition = ImGuiCond.FirstUseEver;
    }

    public void OpenWithFreshDraft()
    {
        draft = WizardDraft.From(plugin.Configuration);
        step = 0;
        IsOpen = true;
    }

    public override void OnClose()
    {
        draft = null;
        step = 0;
    }

    public override void PreDraw()
    {
        var width = Math.Min(600 * MaterialTheme.Metrics.Scale, ImGui.GetMainViewport().WorkSize.X * .9f);
        ImGui.SetNextWindowSize(new Vector2(width, 0), ImGuiCond.Always);
        // Auto-fit must use the same width when predicting wrapped content and scrollbars.
        ImGui.SetNextWindowSizeConstraints(new Vector2(width, 0), new Vector2(width, float.MaxValue));
        if (KranglerPresentation.HasMaterial || plugin.BackgroundBlurEnabled)
        {
            ImGui.PushStyleColor(ImGuiCol.WindowBg, Vector4.Zero);
            backdropColorPushed = true;
        }
        windowMotion.Prepare(this, reducedMotion: !plugin.Configuration.UiStylingEnabled, roundedCorners: plugin.Configuration.UiStylingEnabled);
        movementLock.Apply(this, plugin.Configuration.UiWindowsLocked);
    }

    public override void PostDraw()
    {
        movementLock.Restore(this);
        windowMotion.Restore(this);
        if (backdropColorPushed)
        {
            ImGui.PopStyleColor();
            backdropColorPushed = false;
        }
        UiGui.ImageTitleWithStatus(this, UiText.T(WindowName.Split("##", 2)[0]), plugin.OriginalIcon, status: plugin.TitlebarStatus);
    }

    public override void Draw()
    {
        if (backdropColorPushed)
        {
            ImGui.PopStyleColor();
            backdropColorPushed = false;
        }
        windowMotion.DrawChrome();
        plugin.DrawWindowBackdrop(this);
        using var structuralBackgrounds = MaterialSkin.StructuralBackgroundStyle();
        UiGui.TitleWithButtons(WindowName.Split("##",2)[0], null, this);
        if (MaterialTheme.Current.IsLcars) MaterialLcars.Header(UiText.T(WindowName.Split("##", 2)[0]));
        draft ??= WizardDraft.From(plugin.Configuration);

        if (KranglerPresentation.HasMaterial) MaterialSkin.Heading(UiText.F($"Step {step + 1} of 3"));
        else
        {
            UiGui.Text(UiText.F($"Step {step + 1} of 3"));
            ImGui.Separator();
        }
        ImGui.Spacing();

        var scale = MaterialTheme.Metrics.Scale;
        var viewportHeight = ImGui.GetMainViewport().WorkSize.Y;
        var scrollChoices = viewportHeight < (step == 2 ? 680 : 550) * scale;
        if (scrollChoices)
        {
            var root = ImGui.GetID("");
            var height = Math.Max(ImGui.GetFrameHeight(), viewportHeight * .82f
                - (ImGui.GetCursorScreenPos().Y - ImGui.GetWindowPos().Y) - 3 * ImGui.GetFrameHeight());
            if (ImGui.BeginChild("##KranglerWizardChoices", new Vector2(0, height)))
            {
                ImGuiP.PushOverrideID(root);
                DrawStepChoices();
                ImGui.PopID();
            }
            ImGui.EndChild();
        }
        else DrawStepChoices();

        ImGui.Spacing();
        ImGui.Separator();
        DrawNavigation();
        // Reserve the full lower edge of fractional native controls when the window auto-fits.
        var window = ImGuiP.GetCurrentWindow();
        window.DC.CursorMaxPos = new Vector2(window.DC.CursorMaxPos.X,
            System.MathF.Ceiling(System.MathF.Max(window.DC.CursorMaxPos.Y, ImGui.GetItemRectMax().Y)));
    }

    private void DrawStepChoices()
    {
        switch (step)
        {
            case 0: DrawFeatureStep(); break;
            case 1: DrawSelfAndDtrStep(); break;
            default: DrawReviewStep(); break;
        }
    }

    private void DrawFeatureStep()
    {
        if (KranglerPresentation.HasMaterial) MaterialSkin.Heading(UiText.T("Core privacy choices"), 1);
        else UiGui.Text("Core privacy choices");
        UiGui.TextWrapped("Choose the broad local-only surfaces you want Krangler to change. You can refine every option later in the main window.");
        ImGui.Spacing();

        var gap = ImGui.GetStyle().ItemSpacing.X;
        var leftWidth = Math.Max(CheckboxWidth("Enable Krangler"), Math.Max(CheckboxWidth("Krangle player names"), CheckboxWidth("Garble chat")));
        var rightWidth = Math.Max(CheckboxWidth("Randomize races and clans"),
            Math.Max(CheckboxWidth("Randomize genders"), CheckboxWidth("Randomize appearance details")));
        var width = ImGui.GetContentRegionAvail().X;
        var paired = leftWidth + rightWidth + gap <= width;
        var origin = ImGui.GetCursorScreenPos();
        ImGui.BeginGroup();
        DrawCheckbox("Enable Krangler", draft!.Enabled, value => draft = draft.With(enabled: value));
        DrawCheckbox("Krangle player names", draft.KrangleNames, value => draft = draft.With(krangleNames: value));
        DrawCheckbox("Garble chat", draft.KrangleChat, value => draft = draft.With(krangleChat: value));
        ImGui.EndGroup();
        if (paired)
        {
            ImGui.SameLine();
            ImGui.SetCursorScreenPos(new Vector2(origin.X + Math.Max(leftWidth + gap, Math.Min(width / 2, width - rightWidth)), origin.Y));
        }
        ImGui.BeginGroup();
        DrawCheckbox("Randomize races and clans", draft.KrangleRaces, value => draft = draft.With(krangleRaces: value));
        DrawCheckbox("Randomize genders", draft.KrangleGenders, value => draft = draft.With(krangleGenders: value));
        DrawCheckbox("Randomize appearance details", draft.KrangleAppearance, value => draft = draft.With(krangleAppearance: value));
        ImGui.EndGroup();
    }

    private static float CheckboxWidth(string label)
        => ImGui.GetFrameHeight() + ImGui.GetStyle().ItemInnerSpacing.X + MaterialText.Measure(UiText.T(label)).X;

    private void DrawSelfAndDtrStep()
    {
        if (KranglerPresentation.HasMaterial) MaterialSkin.Heading(UiText.T("Self display and DTR"), 1);
        else UiGui.Text("Self display and DTR");
        UiGui.TextWrapped("Keep your own character stable if desired, and choose how Krangler appears in the server info bar.");
        ImGui.Spacing();

        DrawCheckbox("Do Not Krangle Self", draft!.SkipSelfKrangling, value => draft = draft.With(skipSelfKrangling: value));

        ImGui.BeginDisabled(!draft.SkipSelfKrangling);
        var selfName = draft.CustomSelfDisplayName;
        ImGui.SetNextItemWidth(260*MaterialTheme.Metrics.Scale);
        if (UiGui.InputText("Custom Self Display Name", ref selfName, 64))
            draft = draft.With(customSelfDisplayName: selfName);
        ImGui.EndDisabled();

        ImGui.Spacing();
        DrawCheckbox("Show DTR Bar Entry", draft.DtrBarEnabled, value => draft = draft.With(dtrBarEnabled: value));

        ImGui.BeginDisabled(!draft.DtrBarEnabled);
        var dtrMode = draft.DtrBarMode;
        ImGui.SetNextItemWidth(180*MaterialTheme.Metrics.Scale);
        if (UiGui.Combo("DTR Mode", ref dtrMode, "Text Only\0Icon + Text\0Icon Only\0"))
            draft = draft.With(dtrBarMode: dtrMode);
        ImGui.EndDisabled();
    }

    private void DrawReviewStep()
    {
        if (KranglerPresentation.HasMaterial) MaterialSkin.Heading(UiText.T("Review and apply"), 1);
        else UiGui.Text("Review and apply");
        UiGui.TextWrapped("Finish saves these choices once. Presets, Soul Thief, Amongus, Imaginary Fren, advanced appearance settings, and Racism rules are not changed by this wizard.");
        ImGui.Spacing();

        DrawReviewLine("Master", draft!.Enabled);
        DrawReviewLine("Names", draft.KrangleNames);
        DrawReviewLine("Chat", draft.KrangleChat);
        DrawReviewLine("Race / clan", draft.KrangleRaces);
        DrawReviewLine("Gender", draft.KrangleGenders);
        DrawReviewLine("Appearance", draft.KrangleAppearance);
        DrawReviewLine("Do Not Krangle Self", draft.SkipSelfKrangling);
        UiGui.TextWrapped(UiText.F($"Self display name: {(string.IsNullOrWhiteSpace(draft.CustomSelfDisplayName) ? UiText.T("Keep original") : draft.CustomSelfDisplayName)}"));
        DrawReviewLine("DTR entry", draft.DtrBarEnabled);
        UiGui.Text(UiText.F($"DTR mode: {GetDtrModeName(draft.DtrBarMode)}"));
    }

    private void DrawNavigation()
    {
        using var controls = MaterialControls.Push(MaterialControlContext.Toolbar);
        if (UiGui.Button("Cancel"))
        {
            draft = null;
            IsOpen = false;
            return;
        }

        if (step > 0)
        {
            ImGui.SameLine();
            if (UiGui.Button("Back"))
                step--;
        }

        var label = step < 2 ? "Next" : "Finish";
        var width = MaterialText.Measure(UiText.T(label)).X + 2 * ImGui.GetStyle().FramePadding.X;
        var right = ImGui.GetCursorScreenPos().X + ImGui.GetContentRegionAvail().X;
        if (ImGui.GetItemRectMax().X + ImGui.GetStyle().ItemSpacing.X + width <= right)
        {
            ImGui.SameLine();
            ImGui.SetCursorScreenPos(new Vector2(right - width, ImGui.GetCursorScreenPos().Y));
        }
        if (step < 2)
        {
            if (UiGui.Button("Next"))
                step++;
            return;
        }

        if (!UiGui.Button("Finish"))
            return;

        var completed = draft!;
        plugin.ApplySetupWizardSettings(
            completed.Enabled,
            completed.KrangleNames,
            completed.KrangleChat,
            completed.KrangleRaces,
            completed.KrangleGenders,
            completed.KrangleAppearance,
            completed.SkipSelfKrangling,
            completed.CustomSelfDisplayName,
            completed.DtrBarEnabled,
            completed.DtrBarMode);
        draft = null;
        IsOpen = false;
    }

    private static void DrawCheckbox(string label, bool currentValue, System.Action<bool> update)
    {
        var value = currentValue;
        if (UiGui.Checkbox(label, ref value))
            update(value);
    }

    private static void DrawReviewLine(string label, bool enabled)
        => UiGui.Text(UiText.F("{0}: {1}",UiText.T(label),UiText.T(enabled?"On":"Off")));

    private static string GetDtrModeName(int mode)
        => UiText.T(mode switch
        {
            1 => "Icon + Text",
            2 => "Icon Only",
            _ => "Text Only",
        });
}
