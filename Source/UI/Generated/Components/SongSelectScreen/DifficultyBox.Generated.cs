//Code for SongSelectScreen/DifficultyBox (Container)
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
partial class DifficultyBox : global::Gum.Forms.Controls.FrameworkElement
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
            var element = ObjectFinder.Self.GetElementSave("SongSelectScreen/DifficultyBox") ?? throw new System.InvalidOperationException("Could not find an element named SongSelectScreen/DifficultyBox - did you forget to load a Gum project?");
            element.SetGraphicalUiElement(visual, RenderingLibrary.SystemManagers.Default);
            if(createForms) visual.FormsControlAsObject = new DifficultyBox(visual);
            return visual;
        });
        global::Gum.Forms.Controls.FrameworkElement.DefaultFormsTemplates[typeof(DifficultyBox)] = template;
        ElementSaveExtensions.RegisterGueInstantiation("SongSelectScreen/DifficultyBox", () => 
        {
            var gue = template.CreateContent(null, true) as InteractiveGue;
            return gue;
        });
    }
    public RectangleRuntime Background { get; protected set; }
    public ContainerRuntime DifficultyNameContainer { get; protected set; }
    public ContainerRuntime LevelContainer { get; protected set; }
    public RectangleRuntime LevelRectangle { get; protected set; }
    public TextRuntime LevelLabel { get; protected set; }
    public RectangleRuntime DiffRectangle { get; protected set; }
    public TextRuntime DiffLabel { get; protected set; }

    public int BackgroundFillBlue
    {
        get => Background.FillBlue;
        set => Background.FillBlue = value;
    }

    public int BackgroundFillGreen
    {
        get => Background.FillGreen;
        set => Background.FillGreen = value;
    }

    public int BackgroundFillRed
    {
        get => Background.FillRed;
        set => Background.FillRed = value;
    }

    public string DiffLabelText
    {
        get => DiffLabel.Text;
        set => DiffLabel.Text = value;
    }

    public int DiffRectangleFillBlue
    {
        get => DiffRectangle.FillBlue;
        set => DiffRectangle.FillBlue = value;
    }

    public int DiffRectangleFillGreen
    {
        get => DiffRectangle.FillGreen;
        set => DiffRectangle.FillGreen = value;
    }

    public int DiffRectangleFillRed
    {
        get => DiffRectangle.FillRed;
        set => DiffRectangle.FillRed = value;
    }

    public string LevelLabelText
    {
        get => LevelLabel.Text;
        set => LevelLabel.Text = value;
    }

    public DifficultyBox(InteractiveGue visual) : base(visual)
    {
    }
    public DifficultyBox()
    {



    }
    protected override void ReactToVisualChanged()
    {
        base.ReactToVisualChanged();
        Background = this.Visual?.GetGraphicalUiElementByName("Background") as global::MonoGameGum.GueDeriving.RectangleRuntime;
        DifficultyNameContainer = this.Visual?.GetGraphicalUiElementByName("DifficultyNameContainer") as global::MonoGameGum.GueDeriving.ContainerRuntime;
        LevelContainer = this.Visual?.GetGraphicalUiElementByName("LevelContainer") as global::MonoGameGum.GueDeriving.ContainerRuntime;
        LevelRectangle = this.Visual?.GetGraphicalUiElementByName("LevelRectangle") as global::MonoGameGum.GueDeriving.RectangleRuntime;
        LevelLabel = this.Visual?.GetGraphicalUiElementByName("LevelLabel") as global::MonoGameGum.GueDeriving.TextRuntime;
        DiffRectangle = this.Visual?.GetGraphicalUiElementByName("DiffRectangle") as global::MonoGameGum.GueDeriving.RectangleRuntime;
        DiffLabel = this.Visual?.GetGraphicalUiElementByName("DiffLabel") as global::MonoGameGum.GueDeriving.TextRuntime;
        CustomInitialize();
    }
    //Not assigning variables because Object Instantiation Type is set to By Name rather than Fully In Code
    partial void CustomInitialize();
}
