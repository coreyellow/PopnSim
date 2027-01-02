//Code for SongSelectScreen/DifficultyBoxRow (Container)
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
namespace Content.Components.SongSelectScreen;
[global::Gum.DataTypes.GumElement("SongSelectScreen/DifficultyBoxRow")]
partial class DifficultyBoxRow : global::Gum.Forms.Controls.FrameworkElement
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
            var element = ObjectFinder.Self.GetRequiredElementSave("SongSelectScreen/DifficultyBoxRow");
            element.SetGraphicalUiElement(visual, RenderingLibrary.SystemManagers.Default);
            if(createForms) visual.FormsControlAsObject = new DifficultyBoxRow(visual);
            return visual;
        });
        global::Gum.Forms.Controls.FrameworkElement.DefaultFormsTemplates[typeof(DifficultyBoxRow)] = template;
        ElementSaveExtensions.RegisterGueInstantiation("SongSelectScreen/DifficultyBoxRow", () => 
        {
            var gue = template.CreateContent(null, true) as InteractiveGue;
            return gue;
        });
    }
    public DifficultyBox EasyBox { get; protected set; }
    public DifficultyBox NormalBox { get; protected set; }
    public DifficultyBox HyperBox { get; protected set; }
    public DifficultyBox ExtraBox { get; protected set; }
    public DifficultyBox CustomBox { get; protected set; }

    public string CustomBoxLevelLabelText
    {
        get => CustomBox.LevelLabelText;
        set => CustomBox.LevelLabelText = value;
    }

    public string EasyBoxLevelLabelText
    {
        get => EasyBox.LevelLabelText;
        set => EasyBox.LevelLabelText = value;
    }

    public string ExtraBoxLevelLabelText
    {
        get => ExtraBox.LevelLabelText;
        set => ExtraBox.LevelLabelText = value;
    }

    public string HyperBoxLevelLabelText
    {
        get => HyperBox.LevelLabelText;
        set => HyperBox.LevelLabelText = value;
    }

    public string NormalBoxLevelLabelText
    {
        get => NormalBox.LevelLabelText;
        set => NormalBox.LevelLabelText = value;
    }

    public DifficultyBoxRow(InteractiveGue visual) : base(visual)
    {
    }
    public DifficultyBoxRow()
    {



    }
    protected override void ReactToVisualChanged()
    {
        base.ReactToVisualChanged();
        EasyBox = global::Gum.Forms.GraphicalUiElementFormsExtensions.FindFormsControl<DifficultyBox>(this.Visual,"EasyBox");
        NormalBox = global::Gum.Forms.GraphicalUiElementFormsExtensions.FindFormsControl<DifficultyBox>(this.Visual,"NormalBox");
        HyperBox = global::Gum.Forms.GraphicalUiElementFormsExtensions.FindFormsControl<DifficultyBox>(this.Visual,"HyperBox");
        ExtraBox = global::Gum.Forms.GraphicalUiElementFormsExtensions.FindFormsControl<DifficultyBox>(this.Visual,"ExtraBox");
        CustomBox = global::Gum.Forms.GraphicalUiElementFormsExtensions.FindFormsControl<DifficultyBox>(this.Visual,"CustomBox");
        CustomInitialize();
    }
    //Not assigning variables because Object Instantiation Type is set to By Name rather than Fully In Code
    partial void CustomInitialize();
}
