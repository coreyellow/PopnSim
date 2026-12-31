//Code for SongSelectScreen/DifficultyBoxRow (Container)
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
namespace Content.Components.SongSelectScreen;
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
            var visual = new global::MonoGameGum.GueDeriving.ContainerRuntime();
            var element = ObjectFinder.Self.GetElementSave("SongSelectScreen/DifficultyBoxRow") ?? throw new System.InvalidOperationException("Could not find an element named SongSelectScreen/DifficultyBoxRow - did you forget to load a Gum project?");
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
    public DifficultyBox DifficultyBoxInstance { get; protected set; }
    public DifficultyBox DifficultyBoxInstance1 { get; protected set; }
    public DifficultyBox DifficultyBoxInstance2 { get; protected set; }
    public DifficultyBox DifficultyBoxInstance3 { get; protected set; }
    public DifficultyBox DifficultyBoxInstance4 { get; protected set; }

    public DifficultyBoxRow(InteractiveGue visual) : base(visual)
    {
    }
    public DifficultyBoxRow()
    {



    }
    protected override void ReactToVisualChanged()
    {
        base.ReactToVisualChanged();
        DifficultyBoxInstance = global::Gum.Forms.GraphicalUiElementFormsExtensions.TryGetFrameworkElementByName<DifficultyBox>(this.Visual,"DifficultyBoxInstance");
        DifficultyBoxInstance1 = global::Gum.Forms.GraphicalUiElementFormsExtensions.TryGetFrameworkElementByName<DifficultyBox>(this.Visual,"DifficultyBoxInstance1");
        DifficultyBoxInstance2 = global::Gum.Forms.GraphicalUiElementFormsExtensions.TryGetFrameworkElementByName<DifficultyBox>(this.Visual,"DifficultyBoxInstance2");
        DifficultyBoxInstance3 = global::Gum.Forms.GraphicalUiElementFormsExtensions.TryGetFrameworkElementByName<DifficultyBox>(this.Visual,"DifficultyBoxInstance3");
        DifficultyBoxInstance4 = global::Gum.Forms.GraphicalUiElementFormsExtensions.TryGetFrameworkElementByName<DifficultyBox>(this.Visual,"DifficultyBoxInstance4");
        CustomInitialize();
    }
    //Not assigning variables because Object Instantiation Type is set to By Name rather than Fully In Code
    partial void CustomInitialize();
}
