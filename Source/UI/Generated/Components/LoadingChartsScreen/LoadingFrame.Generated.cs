//Code for LoadingChartsScreen/LoadingFrame (Custom/WindowFrame)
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
namespace Content.Components.LoadingChartsScreen;
partial class LoadingFrame : WindowFrame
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
            var element = ObjectFinder.Self.GetElementSave("LoadingChartsScreen/LoadingFrame") ?? throw new System.InvalidOperationException("Could not find an element named LoadingChartsScreen/LoadingFrame - did you forget to load a Gum project?");
            element.SetGraphicalUiElement(visual, RenderingLibrary.SystemManagers.Default);
            if(createForms) visual.FormsControlAsObject = new LoadingFrame(visual);
            return visual;
        });
        global::Gum.Forms.Controls.FrameworkElement.DefaultFormsTemplates[typeof(LoadingFrame)] = template;
        ElementSaveExtensions.RegisterGueInstantiation("LoadingChartsScreen/LoadingFrame", () => 
        {
            var gue = template.CreateContent(null, true) as InteractiveGue;
            return gue;
        });
    }
    public TextRuntime LoadingText { get; protected set; }
    public TextRuntime BadChartsText { get; protected set; }
    public TextRuntime ProgressText { get; protected set; }
    public TextRuntime FileText { get; protected set; }
    public ProgressBar ProgressBar { get; protected set; }

    public LoadingFrame(InteractiveGue visual) : base(visual)
    {
    }
    public LoadingFrame()
    {



    }
    protected override void ReactToVisualChanged()
    {
        base.ReactToVisualChanged();
        LoadingText = this.Visual?.GetGraphicalUiElementByName("LoadingText") as global::MonoGameGum.GueDeriving.TextRuntime;
        BadChartsText = this.Visual?.GetGraphicalUiElementByName("BadChartsText") as global::MonoGameGum.GueDeriving.TextRuntime;
        ProgressText = this.Visual?.GetGraphicalUiElementByName("ProgressText") as global::MonoGameGum.GueDeriving.TextRuntime;
        FileText = this.Visual?.GetGraphicalUiElementByName("FileText") as global::MonoGameGum.GueDeriving.TextRuntime;
        ProgressBar = global::Gum.Forms.GraphicalUiElementFormsExtensions.TryGetFrameworkElementByName<ProgressBar>(this.Visual,"ProgressBar");
        CustomInitialize();
    }
    //Not assigning variables because Object Instantiation Type is set to By Name rather than Fully In Code
    partial void CustomInitialize();
}
