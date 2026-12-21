//Code for TitleScreen
using Content.Components;
using Content.Components.Controls;
using Content.Components.TitleScreen;
using Gum;
using Gum.Converters;
using Gum.DataTypes;
using Gum.GueDeriving;
using Gum.Managers;
using Gum.Wireframe;
using GumRuntime;
using RenderingLibrary.Graphics;
using System.Linq;
namespace Content.Screens;
[global::Gum.DataTypes.GumElement("TitleScreen")]
partial class TitleScreen : global::Gum.Forms.Controls.FrameworkElement
{
    #if UNITY_5_3_OR_NEWER && !GUM_NO_UNITY_ENGINE
    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    #else
    [System.Runtime.CompilerServices.ModuleInitializer]
    #endif
    public static void RegisterRuntimeType()
    {
        var template = new global::Gum.Forms.VisualTemplate((vm, createForms) =>
        {
            var visual = new global::Gum.GueDeriving.ContainerRuntime();
            var element = ObjectFinder.Self.GetRequiredElementSave("TitleScreen");
            element.SetGraphicalUiElement(visual, RenderingLibrary.SystemManagers.Default);
            if(createForms) visual.FormsControlAsObject = new TitleScreen(visual);
            visual.Width = 0;
            visual.WidthUnits = global::Gum.DataTypes.DimensionUnitType.RelativeToParent;
            visual.Height = 0;
            visual.HeightUnits = global::Gum.DataTypes.DimensionUnitType.RelativeToParent;
            return visual;
        });
        global::Gum.Forms.Controls.FrameworkElement.DefaultFormsTemplates[typeof(TitleScreen)] = template;
        ElementSaveExtensions.RegisterGueInstantiation("TitleScreen", () => 
        {
            var gue = template.CreateContent(null, true) as InteractiveGue;
            return gue;
        });
    }
    public Panel MenuButtons { get; protected set; }
    public ButtonStandard PlayButton { get; protected set; }
    public ButtonStandard OptionsButton { get; protected set; }
    public ButtonStandard ExitButton { get; protected set; }
    public TitleText TitleText { get; protected set; }
    public OptionsWindow OptionsWindow { get; protected set; }
    public FpsCounter FpsCounter { get; protected set; }

    public TitleScreen(InteractiveGue visual) : base(visual)
    {
    }
    public TitleScreen()
    {



    }
    protected override void ReactToVisualChanged()
    {
        base.ReactToVisualChanged();
        MenuButtons = global::Gum.Forms.GraphicalUiElementFormsExtensions.FindFormsControl<Panel>(this.Visual,"MenuButtons");
        PlayButton = global::Gum.Forms.GraphicalUiElementFormsExtensions.FindFormsControl<ButtonStandard>(this.Visual,"PlayButton");
        OptionsButton = global::Gum.Forms.GraphicalUiElementFormsExtensions.FindFormsControl<ButtonStandard>(this.Visual,"OptionsButton");
        ExitButton = global::Gum.Forms.GraphicalUiElementFormsExtensions.FindFormsControl<ButtonStandard>(this.Visual,"ExitButton");
        TitleText = global::Gum.Forms.GraphicalUiElementFormsExtensions.FindFormsControl<TitleText>(this.Visual,"TitleText");
        OptionsWindow = global::Gum.Forms.GraphicalUiElementFormsExtensions.FindFormsControl<OptionsWindow>(this.Visual,"OptionsWindow");
        FpsCounter = global::Gum.Forms.GraphicalUiElementFormsExtensions.FindFormsControl<FpsCounter>(this.Visual,"FpsCounter");
        CustomInitialize();
    }
    //Not assigning variables because Object Instantiation Type is set to By Name rather than Fully In Code
    partial void CustomInitialize();
}
