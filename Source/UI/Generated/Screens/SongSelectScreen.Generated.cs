//Code for SongSelectScreen
using Content.Components;
using Content.Components.SongSelectScreen;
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
[global::Gum.DataTypes.GumElement("SongSelectScreen")]
partial class SongSelectScreen : global::Gum.Forms.Controls.FrameworkElement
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
            var element = ObjectFinder.Self.GetRequiredElementSave("SongSelectScreen");
            element.SetGraphicalUiElement(visual, RenderingLibrary.SystemManagers.Default);
            if(createForms) visual.FormsControlAsObject = new SongSelectScreen(visual);
            visual.Width = 0;
            visual.WidthUnits = global::Gum.DataTypes.DimensionUnitType.RelativeToParent;
            visual.Height = 0;
            visual.HeightUnits = global::Gum.DataTypes.DimensionUnitType.RelativeToParent;
            return visual;
        });
        global::Gum.Forms.Controls.FrameworkElement.DefaultFormsTemplates[typeof(SongSelectScreen)] = template;
        ElementSaveExtensions.RegisterGueInstantiation("SongSelectScreen", () => 
        {
            var gue = template.CreateContent(null, true) as InteractiveGue;
            return gue;
        });
    }
    public BackButton BackButton { get; protected set; }
    public SongWheel SongWheel { get; protected set; }
    public ChartInfo ChartInfo { get; protected set; }
    public FpsCounter FpsCounter { get; protected set; }
    public DifficultyBoxRow DifficultyBoxRow { get; protected set; }

    public SongSelectScreen(InteractiveGue visual) : base(visual)
    {
    }
    public SongSelectScreen()
    {



    }
    protected override void ReactToVisualChanged()
    {
        base.ReactToVisualChanged();
        BackButton = global::Gum.Forms.GraphicalUiElementFormsExtensions.FindFormsControl<BackButton>(this.Visual,"BackButton");
        SongWheel = global::Gum.Forms.GraphicalUiElementFormsExtensions.FindFormsControl<SongWheel>(this.Visual,"SongWheel");
        ChartInfo = global::Gum.Forms.GraphicalUiElementFormsExtensions.FindFormsControl<ChartInfo>(this.Visual,"ChartInfo");
        FpsCounter = global::Gum.Forms.GraphicalUiElementFormsExtensions.FindFormsControl<FpsCounter>(this.Visual,"FpsCounter");
        DifficultyBoxRow = global::Gum.Forms.GraphicalUiElementFormsExtensions.FindFormsControl<DifficultyBoxRow>(this.Visual,"DifficultyBoxRow");
        CustomInitialize();
    }
    //Not assigning variables because Object Instantiation Type is set to By Name rather than Fully In Code
    partial void CustomInitialize();
}
