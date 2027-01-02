//Code for SongSelectScreen/ChartInfo (Custom/WindowFrame)
using Content.Components.Custom;
using Gum;
using Gum.Converters;
using Gum.DataTypes;
using Gum.GueDeriving;
using Gum.Managers;
using Gum.Wireframe;
using GumRuntime;
using RenderingLibrary.Graphics;
using System.Linq;
namespace Content.Components.SongSelectScreen;
[global::Gum.DataTypes.GumElement("SongSelectScreen/ChartInfo")]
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
            var visual = new global::Gum.GueDeriving.ContainerRuntime();
            var element = ObjectFinder.Self.GetRequiredElementSave("SongSelectScreen/ChartInfo");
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

    public string ArtistLabelText
    {
        get => ArtistText.Text;
        set => ArtistText.Text = value;
    }

    public string BpmLabelText
    {
        get => BpmText.Text;
        set => BpmText.Text = value;
    }

    public string ChartDataLabelText
    {
        get => ChartDataText.Text;
        set => ChartDataText.Text = value;
    }

    public string GenreLabelText
    {
        get => GenreText.Text;
        set => GenreText.Text = value;
    }

    public string PackLabelText
    {
        get => PackText.Text;
        set => PackText.Text = value;
    }

    public string SongTitleLabelText
    {
        get => SongTitleText.Text;
        set => SongTitleText.Text = value;
    }

    public ChartInfo(InteractiveGue visual) : base(visual)
    {
    }
    public ChartInfo()
    {



    }
    protected override void ReactToVisualChanged()
    {
        base.ReactToVisualChanged();
        TextStack = this.Visual?.GetGraphicalUiElementByName("TextStack") as global::Gum.GueDeriving.ContainerRuntime;
        SongTitleText = this.Visual?.GetGraphicalUiElementByName("SongTitleText") as global::Gum.GueDeriving.TextRuntime;
        ArtistText = this.Visual?.GetGraphicalUiElementByName("ArtistText") as global::Gum.GueDeriving.TextRuntime;
        GenreText = this.Visual?.GetGraphicalUiElementByName("GenreText") as global::Gum.GueDeriving.TextRuntime;
        PackText = this.Visual?.GetGraphicalUiElementByName("PackText") as global::Gum.GueDeriving.TextRuntime;
        BpmText = this.Visual?.GetGraphicalUiElementByName("BpmText") as global::Gum.GueDeriving.TextRuntime;
        ChartDataText = this.Visual?.GetGraphicalUiElementByName("ChartDataText") as global::Gum.GueDeriving.TextRuntime;
        CustomInitialize();
    }
    //Not assigning variables because Object Instantiation Type is set to By Name rather than Fully In Code
    partial void CustomInitialize();
}
