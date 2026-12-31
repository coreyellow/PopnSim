//Code for SongSelectScreen/ChartInfo (Custom/WindowFrame)
using Content.Components.Custom;
using Gum.Converters;
using Gum.DataTypes;
using Gum.Managers;
using Gum.Wireframe;
using GumRuntime;
using MonoGameGum;
using MonoGameGum.GueDeriving;
using RenderingLibrary.Graphics;
using System.Linq;
namespace Content.Components.SongSelectScreen;
partial class ChartInfo : WindowFrame
{
    #if UNITY_5_3_OR_NEWER && !GUM_NO_UNITY_ENGINE
    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    #else
    [System.Runtime.CompilerServices.ModuleInitializer]
    #endif
    public static new void RegisterRuntimeType()
    {
        var template = new global::Gum.Forms.VisualTemplate((vm, createForms) =>
        {
            var visual = new global::MonoGameGum.GueDeriving.ContainerRuntime();
            var element = ObjectFinder.Self.GetElementSave("SongSelectScreen/ChartInfo") ?? throw new System.InvalidOperationException("Could not find an element named SongSelectScreen/ChartInfo - did you forget to load a Gum project?");
            element.SetGraphicalUiElement(visual, RenderingLibrary.SystemManagers.Default);
            if(createForms) visual.FormsControlAsObject = new ChartInfo(visual);
            return visual;
        });
        global::Gum.Forms.Controls.FrameworkElement.DefaultFormsTemplates[typeof(ChartInfo)] = template;
        ElementSaveExtensions.RegisterGueInstantiation("SongSelectScreen/ChartInfo", () => 
        {
            var gue = template.CreateContent(null, true) as InteractiveGue;
            return gue;
        });
    }
    public ContainerRuntime TextStack { get; protected set; }
    public TextRuntime SongTitleText { get; protected set; }
    public TextRuntime ArtistText { get; protected set; }
    public TextRuntime GenreText { get; protected set; }
    public TextRuntime PackText { get; protected set; }
    public TextRuntime BpmText { get; protected set; }
    public TextRuntime ChartDataText { get; protected set; }

    public ChartInfo(InteractiveGue visual) : base(visual)
    {
    }
    public ChartInfo()
    {



    }
    protected override void ReactToVisualChanged()
    {
        base.ReactToVisualChanged();
        TextStack = this.Visual?.GetGraphicalUiElementByName("TextStack") as global::MonoGameGum.GueDeriving.ContainerRuntime;
        SongTitleText = this.Visual?.GetGraphicalUiElementByName("SongTitleText") as global::MonoGameGum.GueDeriving.TextRuntime;
        ArtistText = this.Visual?.GetGraphicalUiElementByName("ArtistText") as global::MonoGameGum.GueDeriving.TextRuntime;
        GenreText = this.Visual?.GetGraphicalUiElementByName("GenreText") as global::MonoGameGum.GueDeriving.TextRuntime;
        PackText = this.Visual?.GetGraphicalUiElementByName("PackText") as global::MonoGameGum.GueDeriving.TextRuntime;
        BpmText = this.Visual?.GetGraphicalUiElementByName("BpmText") as global::MonoGameGum.GueDeriving.TextRuntime;
        ChartDataText = this.Visual?.GetGraphicalUiElementByName("ChartDataText") as global::MonoGameGum.GueDeriving.TextRuntime;
        CustomInitialize();
    }
    //Not assigning variables because Object Instantiation Type is set to By Name rather than Fully In Code
    partial void CustomInitialize();
}
