//Code for SongSelectScreen
using Content.Components;
using Content.Components.SongSelectScreen;
using Gum.Converters;
using Gum.DataTypes;
using Gum.Managers;
using Gum.Wireframe;
using GumRuntime;
using MonoGameGum;
using MonoGameGum.GueDeriving;
using RenderingLibrary.Graphics;
using System.Linq;
namespace Content.Screens;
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
            var visual = new global::MonoGameGum.GueDeriving.ContainerRuntime();
            var element = ObjectFinder.Self.GetElementSave("SongSelectScreen") ?? throw new System.InvalidOperationException("Could not find an element named SongSelectScreen - did you forget to load a Gum project?");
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

    public SongSelectScreen(InteractiveGue visual) : base(visual)
    {
    }
    public SongSelectScreen()
    {



    }
    protected override void ReactToVisualChanged()
    {
        base.ReactToVisualChanged();
        BackButton = global::Gum.Forms.GraphicalUiElementFormsExtensions.TryGetFrameworkElementByName<BackButton>(this.Visual,"BackButton");
        SongWheel = global::Gum.Forms.GraphicalUiElementFormsExtensions.TryGetFrameworkElementByName<SongWheel>(this.Visual,"SongWheel");
        ChartInfo = global::Gum.Forms.GraphicalUiElementFormsExtensions.TryGetFrameworkElementByName<ChartInfo>(this.Visual,"ChartInfo");
        FpsCounter = global::Gum.Forms.GraphicalUiElementFormsExtensions.TryGetFrameworkElementByName<FpsCounter>(this.Visual,"FpsCounter");
        CustomInitialize();
    }
    //Not assigning variables because Object Instantiation Type is set to By Name rather than Fully In Code
    partial void CustomInitialize();
}
